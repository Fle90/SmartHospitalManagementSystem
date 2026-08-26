using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class ForgotPasswordDto
    {
        [Required(ErrorMessage = "Email Is Required.")]
        [EmailAddress(ErrorMessage ="Invalid Email format.")]
        public string Email { get; set; }
    }
}
