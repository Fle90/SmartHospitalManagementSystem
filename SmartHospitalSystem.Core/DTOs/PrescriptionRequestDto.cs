using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    /// <summary>
    /// DTO used to create a prescription containing one or more prescription items.
    /// </summary>
    public class PrescriptionRequestDto
    {


        /// <summary>
        /// Collection of prescription line items.
        /// </summary>
        [Required(ErrorMessage = "Prescription items are required")]
        [MinLength(1, ErrorMessage = "Prescription must contain at least one drug")]
        public List<PrescriptionItemDto> PrescriptionItems { get; set; } = new List<PrescriptionItemDto>();
        /// <summary>
        /// Identifier of the Appointment for where the prescription is issued.
        /// </summary>
        [Required(ErrorMessage = "PatientId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid patient id")]
        public int AppointmentId { get; set; }

    }
}
