using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    /// <summary>
    /// DTO used to register a patient account and capture profile details.
    /// </summary>
    public class RegisterPatientDto
    {
        /// <summary>
        /// Email address for the patient account.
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
        /// Patient's first name.
        /// </summary>
        [Required(ErrorMessage = "First Name Is Required.")]
        public string FirstName { get; set; }

        /// <summary>
        /// Patient's last name.
        /// </summary>
        [Required(ErrorMessage = "Last Name Is Required.")]
        public string LastName { get; set; }

        /// <summary>
        /// Contact phone number.
        /// </summary>
        [Required(ErrorMessage = "Phone Number Is Required.")]
        [RegularExpression(@"^\+249[91]\d{8}", ErrorMessage = "Invalid Phone Number Format.")]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Patient's date of birth.
        /// </summary>
        [Required(ErrorMessage = "Date Of Birth Is Required.")]
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// Patient's gender.
        /// </summary>
        [Required(ErrorMessage = "Gender Is Required.")]
        public Gender Gender { get; set; }

        /// <summary>
        /// Patient address.
        /// </summary>
        [Required(ErrorMessage = "Address Is Required.")]
        public string Address { get; set; }

    }
}
