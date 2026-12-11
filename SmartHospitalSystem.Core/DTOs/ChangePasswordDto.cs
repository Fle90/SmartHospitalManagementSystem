using System.ComponentModel.DataAnnotations;

namespace SmartHospitalSystem.Core.DTOs
{
    /// <summary>
    /// DTO used to request a change of password for the authenticated user.
    /// </summary>
    public class ChangePasswordDto
    {
        /// <summary>
        /// Current (old) password for verification.
        /// </summary>
        [Required(ErrorMessage = "Old Password Is Required.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", ErrorMessage = "New Password Must Contain At Least 6 Characters, One UpperCase, One Lowercase And One Digite.")]
        public string CurrentPassword { get; set; }

        /// <summary>
        /// New desired password.
        /// </summary>
        [Required(ErrorMessage = "New Password Is Required.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", ErrorMessage = "New Password Must Contain At Least 6 Characters, One UpperCase, One Lowercase And One Digite.")]
        public string NewPassword { get; set; }

        /// <summary>
        /// Confirmation of the new password.
        /// </summary>
        [Required(ErrorMessage = "Confirm  New Password Is Required.")]
        [Compare("NewPassword", ErrorMessage = "Password And Confirm Password Do Not Match.")]
        public string ConfirmNewPassword { get; set; }
    }
}
