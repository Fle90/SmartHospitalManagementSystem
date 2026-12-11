using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using System.Security.Claims;
using System.Text;

namespace SmartHospital.Controllers
{
    /// <summary>
    /// Authentication, registration and account management endpoints.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly IAuthService authService;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IEmailSender emailSender;
        private readonly IConfiguration config;

        public RegisterController(IAuthService authService, UserManager<ApplicationUser> userManager, IEmailSender emailSender, IConfiguration config)
        {
            this.authService = authService;
            this.userManager = userManager;
            this.emailSender = emailSender;
            this.config = config;
        }

        /// <summary>
        /// Authenticates a user and returns an authentication response (for example a JWT).
        /// </summary>
        [HttpPost("Login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            var result = await authService.LoginAsync(model);
            if (result.IsAuthSuccessful)
            {
                return Ok(result);
            }
            return Unauthorized(new { Message = result.ErrorMessage });
        }

        /// <summary>
        /// Registers a new patient account and sends an email confirmation token.
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterPatient([FromBody] RegisterPatientDto model)
        {
            var result = await authService.RegisterPatientAsync(model);
            if (result.Succeeded)
            {
                var User = await userManager.FindByEmailAsync(model.Email);
                var Token = await authService.GenerateEmailConfirmationTokenAsync(User);
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(Token));
                var ConfirmationLink = $"{config["FrontendUrl"]}/confirm-email?userId={User.Id}&token={encodedToken}";
                var emailBody = $@"
                    <div style='font-family: ""Segoe UI"", Tahoma, Geneva, sans-serif; max-width: 600px; margin: auto; border: 1px solid #e0e0e0; border-radius: 12px; overflow: hidden; color: #333;'>
                        <div style='background-color: #007bff; padding: 30px; text-align: center;'>
                            <h1 style='color: white; margin: 0; font-size: 24px;'>Welcome to [Clinic Name]</h1>
                        </div>
                        <div style='padding: 30px; line-height: 1.6;'>
                            <h2 style='color: #007bff;'>Hello {model.FirstName},</h2>
                            <p>Thank you for choosing our clinic. We are committed to providing you with the best healthcare services.</p>
                            <p>To complete your registration and secure your account, please click the button below:</p>
        
                            <div style='text-align: center; margin: 35px 0;'>
                                <a href='{ConfirmationLink}' style='background-color: #28a745; color: white; padding: 15px 35px; text-decoration: none; border-radius: 6px; font-weight: bold; display: inline-block;'>Confirm My Account</a>
                            </div>
        
                            <p style='font-size: 14px; color: #666;'>If the button doesn't work, copy and paste this link into your browser:</p>
                            <p style='font-size: 12px; color: #007bff; word-break: break-all;'>{ConfirmationLink}</p>
                            <hr style='border: 0; border-top: 1px solid #eee; margin: 20px 0;'>
                            <p style='font-size: 13px; color: #999; text-align: center;'>If you did not create this account, please ignore this email.</p>
                        </div>
                    </div>";
                await emailSender.SendEmailAsync(
                    model.Email,
                   $"Welcome! Confirm Your Account - {config["HospitalName"]}",
                    emailBody
                );
                return CreatedAtAction(nameof(ConfirmEmail), new { userId = User.Id, token = encodedToken },
                    new { Message = "User registered successfully", ConfirmationLink });

            }
            if (result.Errors.Any(e => e.Code.Contains("DuplicateUserName") || e.Code.Contains("DuplicateEmail")))
            {
                return Conflict(new { Message = "مستخدم بهذا البريد مسجل سابقاً." });
            }
            return BadRequest(new { Errors = result.Errors.Select(e => e.Description) });
        }

        /// <summary>
        /// Registers a new doctor account (administrative action) and sends confirmation token.
        /// </summary>
        [HttpPost("Doctor")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RegisterDoctor([FromBody] RegisterDoctorDto model)
        {
            var result = await authService.RegisterDoctorAsync(model);
            if (result.Succeeded)
            {
                var User = await userManager.FindByEmailAsync(model.Email);
                var Token = await authService.GenerateEmailConfirmationTokenAsync(User);
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(Token));
                var ConfirmationLink = $"{config["FrontendUrl"]}/confirm-email?userId={User.Id}&token={encodedToken}";
                var emailBody = $@"
                    <div style='font-family: ""Segoe UI"", Tahoma, Geneva, sans-serif; max-width: 600px; margin: auto; border: 1px solid #e0e0e0; border-radius: 12px; overflow: hidden; color: #333;'>
                        <div style='background-color: #2d3e50; padding: 30px; text-align: center;'>
                            <h1 style='color: white; margin: 0; font-size: 24px;'>Medical Staff Portal</h1>
                        </div>
                        <div style='padding: 30px; line-height: 1.6;'>
                            <h2 style='color: #2d3e50;'>Dear Dr. {model.LastName},</h2>
                            <p>Your professional account has been successfully created in the <b>{config["HospitalName"]}</b> management system.</p>
                            <p>Please activate your credentials to start managing your appointments and patient records:</p>
        
                            <div style='text-align: center; margin: 35px 0;'>
                                <a href='{ConfirmationLink}' style='background-color: #007bff; color: white; padding: 15px 35px; text-decoration: none; border-radius: 6px; font-weight: bold; display: inline-block;'>Activate Doctor Account</a>
                            </div>
        
                            <p style='font-size: 14px; color: #666;'>Access Security Token (Internal Use Only):</p>
                            <code style='background: #f4f4f4; padding: 5px; border-radius: 4px; display: block; word-break: break-all;'>{encodedToken}</code>
        
                            <hr style='border: 0; border-top: 1px solid #eee; margin: 20px 0;'>
                            <p style='font-size: 12px; color: #999;'>Note: This activation link is valid for 24 hours. For technical support, contact the IT department.</p>
                        </div>
                    </div>";
                await emailSender.SendEmailAsync(
                    model.Email,
                    $"Medical Staff Activation - {config["HospitalName"]}",
                    emailBody
                );
                return CreatedAtAction(nameof(ConfirmEmail), new { userId = User.Id, token = encodedToken },
                    new { Message = "User registered successfully", ConfirmationLink });
            }
            if (result.Errors.Any(e => e.Code.Contains("DuplicateUserName") || e.Code.Contains("DuplicateEmail")))
            {
                return Conflict(new { Message = "مستخدم بهذا البريد مسجل سابقاً." });
            }
            return BadRequest(new { Errors = result.Errors.Select(e => e.Description) });
        }

        /// <summary>
        /// Confirms a user's email address given an encoded token from the frontend.
        /// </summary>
        [HttpPost("ConfirmEmail")]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(ConfirmEmailDto confirmEmail)
        {
            var user = await userManager.FindByIdAsync(confirmEmail.userId);
            if (user == null) return NotFound();
            var token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(confirmEmail.token));
            var result = await authService.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                return Ok("Email Confirmed Successfully.you can now login");
            }
            return BadRequest(new { Errors = result.Errors.Select(e => e.Description) });
        }

        /// <summary>
        /// Changes the password for the currently authenticated user.
        /// </summary>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }
            var result = await authService.ChangePasswordAsync(user.Id, model);
            if (result.Succeeded)
            {
                return Ok("Password changed successfully.");
            }
            return BadRequest(new { Errors = result.Errors.Select(e => e.Description) });
        }

        /// <summary>
        /// Initiates a forgot-password flow by sending a reset link to the user's email.
        /// </summary>
        [HttpPost("ForgotPassword")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto model)
        {
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null) return Ok("If your email exists, a reset link has been sent.");

            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));


            var resetLink = $"{config["FrontendUrl"]}/reset-password?email={user.Email}&token={encodedToken}";
            string emailBody = $@"
                    <div style='font-family: ""Segoe UI"", Tahoma, Geneva, sans-serif; max-width: 550px; margin: 20px auto; border: 1px solid #eee; border-radius: 15px; overflow: hidden; box-shadow: 0 4px 10px rgba(0,0,0,0.05);'>
                        <div style='background-color: #f8f9fa; padding: 25px; text-align: center; border-bottom: 2px solid #007bff;'>
                            <h2 style='color: #2d3e50; margin: 0;'>Password Reset Request</h2>
                        </div>
                        <div style='padding: 30px; background-color: #ffffff; color: #444; line-height: 1.6;'>
                            <p>Hello,</p>
                            <p>We received a request to reset the password for your <b>{config["HospitalName"]}</b> account. No changes have been made yet.</p>
                            <p>You can reset your password by clicking the secure button below:</p>
        
                            <div style='text-align: center; margin: 35px 0;'>
                                <a href='{resetLink}' style='background-color: #007bff; color: #ffffff; padding: 14px 30px; text-decoration: none; border-radius: 8px; font-weight: bold; font-size: 16px; display: inline-block; transition: background-color 0.3s;'>Reset My Password</a>
                            </div>
        
                            <p style='font-size: 14px; color: #777;'><b>Note:</b> This link will expire in 1 hour. If you did not request this, please ignore this email or contact support if you have concerns.</p>
        
                            <hr style='border: 0; border-top: 1px solid #eee; margin: 25px 0;'>
                            <p style='font-size: 12px; color: #999; text-align: center;'>
                                This is an automated message, please do not reply directly to this email.
                            </p>
                        </div>
                    </div>";

            await emailSender.SendEmailAsync(user.Email, "Reset Your Password", emailBody);

            return Ok(new { Message = "Reset link sent to your email." });
        }

        /// <summary>
        /// Completes the password reset using the provided token and new password.
        /// </summary>
        [HttpPost("ResetPassword")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto model)
        {
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null) return BadRequest("Invalid Request");

            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token));

            var result = await userManager.ResetPasswordAsync(user, decodedToken, model.NewPassword);

            if (result.Succeeded)
                return Ok("Password has been reset successfully.");

            return BadRequest(result.Errors);
        }

        /// <summary>
        /// Assigns a role to an existing user.
        /// </summary>
        [HttpPost("assign-role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto model)
        {
            var result = await authService.AssignRoleAsync(model.UserId, model.RoleName);
            if (result.Succeeded)
            {
                return Ok(new { Message = $"Role '{model.RoleName}' assigned to user '{model.UserId}' successfully." });
            }
            return BadRequest(new { Errors = result.Errors.Select(e => e.Description) });
        }

        /// <summary>
        /// Adds a new employee account (doctor/other staff) and sends activation email.
        /// </summary>
        [HttpPost("AddEmployee")]
        [Authorize(Roles = "Admin, Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddEmployee([FromBody] RegisterEmployeeDto model)
        {
            var result = await authService.RegisterEmployeeAsync(model, model.RoleName);
            if (result.Succeeded)
            {
                var User = await userManager.FindByEmailAsync(model.Email);
                var Token = await authService.GenerateEmailConfirmationTokenAsync(User);
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(Token));
                var ConfirmationLink = $"{config["FrontendUrl"]}/confirm-email?userId={User.Id}&token={encodedToken}";
                var emailBody = $@"
                    <div style='font-family: ""Segoe UI"", Tahoma, Geneva, sans-serif; max-width: 600px; margin: auto; border: 1px solid #e0e0e0; border-radius: 12px; overflow: hidden; color: #333;'>
                        <div style='background-color: #2d3e50; padding: 30px; text-align: center;'>
                            <h1 style='color: white; margin: 0; font-size: 24px;'>Medical Staff Portal</h1>
                        </div>
                        <div style='padding: 30px; line-height: 1.6;'>
                            <h2 style='color: #2d3e50;'>Hello!</h2>
                            <p>Your professional account has been successfully created in the <b>{config["HospitalName"]}</b> management system.</p>
                            <p>Please activate your credentials to begin performing the tasks you are authorized to do:</p>
        
                            <div style='text-align: center; margin: 35px 0;'>
                                <a href='{ConfirmationLink}' style='background-color: #007bff; color: white; padding: 15px 35px; text-decoration: none; border-radius: 6px; font-weight: bold; display: inline-block;'>Activate Account</a>
                            </div>
        
                            <p style='font-size: 14px; color: #666;'>Access Security Token (Internal Use Only):</p>
                            <code style='background: #f4f4f4; padding: 5px; border-radius: 4px; display: block; word-break: break-all;'>{encodedToken}</code>
        
                            <hr style='border: 0; border-top: 1px solid #eee; margin: 20px 0;'>
                            <p style='font-size: 12px; color: #999;'>Note: This activation link is valid for 24 hours. For technical support, contact the IT department.</p>
                        </div>
                    </div>";
                await emailSender.SendEmailAsync(
                    model.Email,
                    $"Medical Staff Activation - {config["HospitalName"]}",
                    emailBody
                );
                return CreatedAtAction(nameof(ConfirmEmail), new { userId = User.Id, token = encodedToken }, new { Message = "User registered successfully", ConfirmationLink });
            }
            if (result.Errors.Any(e => e.Code.Contains("DuplicateUserName") || e.Code.Contains("DuplicateEmail")))
            {
                
                return Conflict(new { Message = "مستخدم بهذا البريد مسجل سابقاً." });
            }
            return BadRequest(result.Errors);
        }

        /// <summary>
        /// endpoint to retrieve a paginated list of all users in the system.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers([FromQuery] PaginationParams? pp)
        {
            var users = await authService.GetAllUsersAsync(pp);
            return Ok(users);
        }
        /// <summary>
        /// endpoint to retrieve a list of all roles defined in the system.
        /// </summary>
        [HttpGet("roles")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await authService.GetAllRolesAsync();
            return Ok(roles);
        }
        /// <summary>
        /// endpoint to retrieve a paginated list of all users assigned to a specific role.
        /// </summary>
        [HttpGet("{RoleName}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsersInRole(string RoleName, [FromQuery] PaginationParams? pp)
        {
            var users = await authService.GetUsersByRoleAsync(RoleName, pp);
            return Ok(users);

        }
    } 
}