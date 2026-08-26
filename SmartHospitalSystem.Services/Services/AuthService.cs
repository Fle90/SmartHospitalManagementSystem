using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Core.Models.Enums;
using SmartHospitalSystem.Infrastructure.ApplicationDbContext;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SmartHospitalSystem.Services.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManger;
        private readonly ITokenService tokenService;
        private readonly IRepository<Patient> patientRepository;
        private readonly IRepository<Doctor> doctorRepository;
        private readonly IMapper mapper;
        private readonly HospitalDbContext context;
        private readonly RoleManager<IdentityRole> roleManager;

        public AuthService(UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            SignInManager<ApplicationUser> signInManger,
           ITokenService tokenService,
           IRepository<Patient> patientRepository,
           IRepository<Doctor> doctorRepository,
           IMapper mapper,
           HospitalDbContext context
            )
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.signInManger = signInManger;
            this.tokenService = tokenService;
            this.patientRepository = patientRepository;
            this.doctorRepository = doctorRepository;
            this.mapper = mapper;
            this.context = context;
        }
        public async Task<IdentityResult> AssignRoleAsync(string userId, string roleName)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null) return IdentityResult.Failed(new IdentityError { Description = $"User With ID {userId} Not Found" });
            if (!user.IsActive)
                throw new UnauthorizedAccessException("Account is disabled");
            var isAlredyInRole = await userManager.IsInRoleAsync(user, roleName);
            if(isAlredyInRole) return IdentityResult.Success;
            var result = await userManager.AddToRoleAsync(user, roleName);
            return result;
        }

        public async Task<IdentityResult> ChangePasswordAsync(string userId, ChangePasswordDto changePassword)
        {
            var user =  await userManager.FindByIdAsync(userId);
            if (!user.IsActive)
                throw new UnauthorizedAccessException("Account is disabled");
            if (user == null) return IdentityResult.Failed(new IdentityError { Description = $"User With ID {userId} Not Found" });
            var result = await userManager.ChangePasswordAsync(user, changePassword.CurrentPassword, changePassword.NewPassword);
            return result;
        }

        public Task<IdentityResult> ConfirmEmailAsync(ApplicationUser user, string token)
        {
            return userManager.ConfirmEmailAsync(user, token);
        }

        public Task<string> GenerateEmailConfirmationTokenAsync(ApplicationUser user)
        {
            return userManager.GenerateEmailConfirmationTokenAsync(user);
        }

        public async  Task<IEnumerable<RolesDto>> GetAllRolesAsync()
        {
            var roles = await roleManager.Roles
                .Select(r => new RolesDto
                {
                    Id = r.Id,
                    Name = r.Name
                })
                .ToListAsync();

            return roles;
        }

        public async Task<PaginationResult<UserDto>> GetAllUsersAsync(PaginationParams? pp)
        {
            IQueryable<ApplicationUser> query = userManager.Users
                    .Include(u => u.PatientProfile)
                    .Include(u => u.DoctorProfile).ThenInclude(d => d.Specialization);
            int pageNumber = pp?.PageNumber ?? 1;
            int pageSize = pp?.PageSize ?? 20;
            if (pp != null)
            {
                 query = query.Skip((pp.PageNumber - 1) * pp.PageSize)
                                   .Take(pp.PageSize);
            }
            var users = await query.ToListAsync();
            var userDtos = mapper.Map<List<UserDto>>(users);

            for (int i = 0; i < users.Count; i++)
            {
                var roles = await userManager.GetRolesAsync(users[i]);
                userDtos[i].RoleName = string.Join(", ", roles);
            }
            return new PaginationResult<UserDto>()
            {
                Data = userDtos,
                TotalCount = await userManager.Users.CountAsync(),
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<PaginationResult<UserDto>> GetUsersByRoleAsync(string roleName, PaginationParams? pp)
        {
            int pageNumber = pp?.PageNumber ?? 1;
            int pageSize = pp?.PageSize ?? 20;

            roleName = roleName?.Trim();

            IQueryable<ApplicationUser> query = userManager.Users
                .AsNoTracking()
                .Include(u => u.PatientProfile)
                .Include(u => u.DoctorProfile)
                    .ThenInclude(d => d.Specialization)
                .Where(u => context.UserRoles
                    .Any(ur => ur.UserId == u.Id &&
                               context.Roles.Any(r => r.Id == ur.RoleId && r.Name == roleName)));

            var totalCount = await query.CountAsync();

            var users = await query
                .OrderBy(u => u.UserName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var userDtos = mapper.Map<List<UserDto>>(users);

            for (int i = 0; i < users.Count; i++)
            {
                var roles = await userManager.GetRolesAsync(users[i]);
                userDtos[i].RoleName = string.Join(", ", roles);
            }

            return new PaginationResult<UserDto>
            {
                Data = userDtos,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto login)
        {
            var user = await userManager.FindByEmailAsync(login.Email);

            if (user == null)
            {
                return new AuthResponseDto
                {
                    IsAuthSuccessful = false,
                    ErrorMessage = "Invalid Credentials"
                };
            };
            if (!user.IsActive)
                throw new UnauthorizedAccessException("Account is disabled");
            var result = await signInManger.PasswordSignInAsync(user, login.Password, false, lockoutOnFailure: true);
            if (result.Succeeded) 
            {
                if (!user.EmailConfirmed)
                {
                    return new AuthResponseDto
                    {
                        IsAuthSuccessful = false,
                        ErrorMessage = "Please confirm your email first"
                    };
                }
                var token =  await tokenService.GenerateToken(user);
                return new AuthResponseDto
                {
                    IsAuthSuccessful = true,
                    Token = token,
                    UserId = user.Id,
                    Email = user.Email
                };
            }
            else
            {
                return new AuthResponseDto { IsAuthSuccessful = false, ErrorMessage = "Invalid Credentials" };
            }
        }

        public async Task<IdentityResult> RegisterDoctorAsync(RegisterDoctorDto doctorDto)
        {
            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                var user = new ApplicationUser
                {
                    UserName = doctorDto.Email,
                    Email = doctorDto.Email
                };

                var result = await userManager.CreateAsync(user, doctorDto.Password);
                if (!result.Succeeded)
                {
                    return result;
                }
                
                var DoctorProfile = mapper.Map<Doctor>(doctorDto);
                DoctorProfile.UserId = user.Id;
                await doctorRepository.AddAsync(DoctorProfile);
                await doctorRepository.SaveAsync();

                await userManager.AddToRoleAsync(user, "Doctor");
                await transaction.CommitAsync();
                return IdentityResult.Success;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IdentityResult> RegisterEmployeeAsync(RegisterEmployeeDto model, RoleNames RoleName)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
            };
            var result = await userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                return result;
            }
            var assignRole = await AssignRoleAsync(user.Id, RoleName.ToString());
            if(!assignRole.Succeeded)
            {
                await userManager.DeleteAsync(user);
                return result;
            }
            return IdentityResult.Success;
        }

        public async Task<IdentityResult> RegisterPatientAsync(RegisterPatientDto patientDto)
        {
            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                var user = new ApplicationUser
                {
                    UserName = patientDto.Email,
                    Email = patientDto.Email,
                };

                var result = await userManager.CreateAsync(user, patientDto.Password);
                if (!result.Succeeded)
                {
                    return result;

                }
                var patientProfile = mapper.Map<Patient>(patientDto);
                patientProfile.UserId = user.Id;
                await patientRepository.AddAsync(patientProfile);
                await patientRepository.SaveAsync();

                await userManager.AddToRoleAsync(user, "Patient");
                await transaction.CommitAsync();
                return IdentityResult.Success;
            }
            catch { await transaction.RollbackAsync(); throw; }
        }

    }
}
