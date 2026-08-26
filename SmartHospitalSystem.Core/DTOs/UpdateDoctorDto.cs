using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class UpdateDoctorDto
    {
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
        /// Specialty ID.
        /// </summary>
        public int SpecialtyId { get; set; }
    }
}
