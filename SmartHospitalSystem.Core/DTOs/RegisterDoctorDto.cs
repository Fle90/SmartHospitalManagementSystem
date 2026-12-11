using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    /// <summary>
    /// DTO used to register a new doctor account and associated profile information.
    /// </summary>
    public class RegisterDoctorDto
    {
        /// <summary>
        /// Doctor's first name.
        /// </summary>
        [Required(ErrorMessage = "First Name Is Required.")]
        public string FirstName { get; set; }

        /// <summary>
        /// Doctor's last name.
        /// </summary>
        [Required(ErrorMessage = "Last Name Is Required.")]
        public string LastName { get; set; }

        /// <summary>
        /// Email address used as the account username.
        /// </summary>
        [Required(ErrorMessage = "Email Is Required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Format.")]
        public string Email { get; set; }

        /// <summary>
        /// Account password.
        /// </summary>
        [Required(ErrorMessage = "Password Is Required.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", ErrorMessage = "Password Must Contain At Least 6 Characters, One UpperCase, One Lowercase And One Digite.")]
        public string Password { get; set; }

        /// <summary>
        /// Confirmation of the password.
        /// </summary>
        [Required(ErrorMessage = "Confirm Password Is Required.")]
        [Compare("Password", ErrorMessage = "Password And Confirm Password Do Not Match.")]
        public string ConfirmPassword { get; set; }

        /// <summary>
        /// Contact phone number in the expected national format.
        /// </summary>
        [Required(ErrorMessage = "Phone Number Is Required.")]
        [RegularExpression(@"^\+249[91]\d{8}", ErrorMessage = "Invalid Phone Number Format.")]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Identifier of the medical specialty.
        /// </summary>
        [Required(ErrorMessage = "SpecialtyID Number Is Required.")]
        public int SpecialtyID { get; set; }

        /// <summary>
        /// Gender enumeration value.
        /// </summary>
        [Required(ErrorMessage = "Gender Number Is Required.")]
        public Gender Gender { get; set; }

        /// <summary>
        /// Postal or street address for the doctor.
        /// </summary>
        [Required(ErrorMessage = "Address Is Required.")]
        public string Address { get; set; }

    }
}
