using Microsoft.AspNetCore.Identity;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterEmployeeAsync(RegisterEmployeeDto model, RoleNames RoleName);
        Task<IdentityResult> RegisterPatientAsync(RegisterPatientDto patientDto);
        Task<IdentityResult> RegisterDoctorAsync(RegisterDoctorDto doctorDto);
        Task<AuthResponseDto> LoginAsync(LoginDto login);

        Task<IdentityResult> AssignRoleAsync(string userId, string roleName);

        Task<string> GenerateEmailConfirmationTokenAsync(ApplicationUser user);
        Task<IdentityResult> ConfirmEmailAsync(ApplicationUser user, string token);
        Task<IdentityResult> ChangePasswordAsync(String userId, ChangePasswordDto changePassword);

        Task<PaginationResult<UserDto>> GetAllUsersAsync(PaginationParams? pp);
        Task<IEnumerable<RolesDto>> GetAllRolesAsync();
        Task<PaginationResult<UserDto>> GetUsersByRoleAsync(string roleName, PaginationParams? pp);


    }
}
