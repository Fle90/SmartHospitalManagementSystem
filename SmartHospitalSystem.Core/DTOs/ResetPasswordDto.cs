using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class ResetPasswordDto
    {

        [Required(ErrorMessage = "Email Is Required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Format.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password Is Required.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", ErrorMessage = "Password Must Contain At Least 6 Characters, One UpperCase, One Lowercase And One Digite.")]
        public string NewPassword { get; set; }
        [Required(ErrorMessage = "Confirm Password Is Required.")]
        [Compare("NewPassword", ErrorMessage = "Password And Confirm Password Do Not Match.")]
        public string ConfirmPassword { get; set; }
        [Required(ErrorMessage = "Token Is Required.")]
        public string Token { get; set; }
    }
}
