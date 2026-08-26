using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Email Is Required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Format.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password Is Required.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", ErrorMessage = "Password Must Contain At Least 6 Characters, One UpperCase, One Lowercase And One Digite.")]
        public string Password { get; set; }
    }
}
