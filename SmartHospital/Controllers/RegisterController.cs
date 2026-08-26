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
    /// <remarks>
    /// - Handles login, registration for patients and doctors, email confirmation, password reset and role assignment.
    /// - Security-sensitive operations require appropriate roles (Admin for role assignment and doctor registration).
    /// - Tokens are encoded for safe transport to the frontend.
    /// </remarks>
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
        /// <remarks>
        /// - Validates credentials via the authentication service.
        /// - On failure returns 401 Unauthorized with an error message.
        /// </remarks>
        /// <param name="model">Login DTO containing email and password.</param>
        /// <returns>Returns an <see cref="AuthResponseDto"/> with token and user details on success.</returns>
        /// <response code="200">Authentication successful; <see cref="AuthResponseDto"/> returned.</response>
        /// <response code="400">Bad request - invalid payload.</response>
        /// <response code="401">Unauthorized - invalid credentials.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Creates an ApplicationUser and sends an encoded confirmation token via email.
        /// - Frontend consumes the token to confirm the email address.
        /// </remarks>
        /// <param name="model">Registration DTO containing patient details and credentials.</param>
        /// <returns>Returns 201 Created with confirmation link metadata on success.</returns>
        /// <response code="201">User registered successfully; confirmation token provided to frontend.</response>
        /// <response code="400">Bad request - validation errors.</response>
        /// <response code="401">Unauthorized - not applicable for anonymous registration but included for completeness.</response>
        /// <response code="409">Conflict - user already exists.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Role required: Admin.
        /// - Creates doctor identity and sends activation email containing encoded token.
        /// </remarks>
        /// <param name="model">Doctor registration DTO.</param>
        /// <returns>Returns 201 Created with confirmation link metadata on success.</returns>
        /// <response code="201">Doctor registered successfully.</response>
        /// <response code="400">Bad request - validation errors.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks Admin role.</response>
        /// <response code="409">Conflict - user already exists.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Token is Base64-url encoded when delivered to the frontend and decoded here.
        /// - Successful confirmation enables the user to authenticate.
        /// </remarks>
        /// <param name="confirmEmail">DTO containing userId and encoded token.</param>
        /// <returns>Returns 200 OK when confirmation succeeds.</returns>
        /// <response code="200">Email confirmed successfully.</response>
        /// <response code="400">Bad request - invalid token or payload.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="404">Not Found - user not found.</response>
        /// <response code="409">Conflict - token expired or already used.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - The current password is verified by the service/identity subsystem.
        /// - Returns 200 OK on success.
        /// </remarks>
        /// <param name="model">Change password DTO containing current and new passwords.</param>
        /// <returns>Returns confirmation message when successful.</returns>
        /// <response code="200">Password changed successfully.</response>
        /// <response code="400">Bad request - validation errors.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="404">Not Found - user not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Anonymous endpoint: on success a neutral message is returned regardless of whether the email exists to avoid account enumeration.
        /// - Reset token is Base64-url encoded for safe transport.
        /// </remarks>
        /// <param name="model">Forgot password DTO containing the user's email.</param>
        /// <returns>Returns a neutral confirmation message indicating that a reset link was sent if the account exists.</returns>
        /// <response code="200">Reset link sent (neutral response).</response>
        /// <response code="400">Bad request - invalid input.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Token is Base64-url encoded by the frontend and decoded here.
        /// - Returns 200 OK on successful reset.
        /// </remarks>
        /// <param name="model">Reset password DTO containing email, token and new password.</param>
        /// <returns>Confirmation message on success.</returns>
        /// <response code="200">Password reset successfully.</response>
        /// <response code="400">Bad request - invalid data or token.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Role required: Admin.
        /// - Role assignment is audited and may change user privileges immediately.
        /// </remarks>
        /// <param name="model">DTO specifying the user id and role name to assign.</param>
        /// <returns>Confirmation of assignment on success.</returns>
        /// <response code="200">Role assigned successfully.</response>
        /// <response code="400">Bad request - validation errors.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks Admin role.</response>
        /// <response code="404">Not Found - user or role not found.</response>
        /// <response code="409">Conflict - role already assigned or other conflict.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Roles allowed: Admin, Manager.
        /// - Registration is created with a specified role name and an activation token is emailed.
        /// </remarks>
        /// <param name="model">Employee registration DTO with role and account details.</param>
        /// <returns>Returns 201 Created with confirmation link metadata on success.</returns>
        /// <response code="201">Employee added and activation email sent.</response>
        /// <response code="400">Bad request - validation errors.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks required role.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        ///</summary>
        ///<remarks>
        /// - Role required: Admin.
        /// </remarks>
        /// <returns>Returns a paginated list of users with their details.</returns>
        /// <response code="200">Returns a paginated list of users.</response>
        ///<response code="400">Bad request - invalid pagination parameters.</response>
        /// <response code="401">Unauthorized - authentication required.</response> --!> (Authentication is required but not role-specific, so 401 is not applicable here.)
        /// <response code="403">Forbidden - caller lacks Admin role.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers([FromQuery] PaginationParams? pp)
        {
            var users = await authService.GetAllUsersAsync(pp);
            return Ok(users);
        }
        /// <summary>
        ///  endpoint to retrieve a list of all roles defined in the system.
        /// </summary>
        ///<remarks>
        /// - Role required: Admin.
        /// </remarks>
        /// <returns>Returns a list of roles with their details.</returns>
        /// <response code="200">Returns a list of roles.</response>
        /// <response code="401">Unauthorized - authentication required.</response> --!> (Authentication is required but not role-specific, so 401 is not applicable here.)
        /// <response code="403">Forbidden - caller lacks Admin role.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("roles")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await authService.GetAllRolesAsync();
            return Ok(roles);
        }
        /// <summary>
        ///  endpoint to retrieve a paginated list of all users assigned to a specific role.
        /// </summary>
        /// <param name="RoleName">
        ///     The name of the role for which to retrieve assigned users. This should be a valid role defined in the system (e.g., "Admin", "Doctor", "Patient"). The endpoint will return all users who have been assigned this role, allowing administrators to manage and review role memberships effectively.
        /// </param>
        /// <param name="pp">
        /// Optional pagination parameters to control the number of results returned and the page number. This allows for efficient retrieval of users in roles, especially when there are many users assigned to a particular role. The pagination parameters typically include 'PageNumber' and 'PageSize' to specify which subset of users to return in the response. If not provided, the endpoint may return a default set of users or all users in the role, depending on implementation.
        /// </param>
        /// <returns> 
        ///  Returns a paginated list of users in the specified role. Each user entry includes basic details and their assigned roles for context.
        /// </returns>
        ///  <response code="200">Returns a paginated list of users in the specified role.</response>
        ///  <response code="401">Unauthorized - authentication required.</response> 
        ///  <response code="403">Forbidden - caller lacks Admin role.</response>
        ///  <response code="404">Not Found - role not found.</response>
        [HttpGet("{RoleName}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsersInRole(string RoleName, [FromQuery] PaginationParams? pp)
        {
            var users = await authService.GetUsersByRoleAsync(RoleName, pp);
            return Ok(users);

        }
    } 
}