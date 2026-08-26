using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    /// <summary>
    /// Summary representation of a doctor used in lists and search results.
    /// </summary>
    public class DoctorDto
    {
        /// <summary>
        /// Doctor identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Doctor first name.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Doctor last name.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Doctor gender.
        /// </summary>
        public Gender Gender { get; set; }

        /// <summary>
        /// Postal or street address.
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Contact phone number.
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Human-readable specialty name.
        /// </summary>
        public string Specialty { get; set; }
    }
}
