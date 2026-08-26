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
        /// <remarks>Validation: required and must contain at least one item.</remarks>
        [Required(ErrorMessage = "Prescription items are required")]
        [MinLength(1, ErrorMessage = "Prescription must contain at least one drug")]
        public List<PrescriptionItemDto> PrescriptionItems { get; set; } = new List<PrescriptionItemDto>();
        /// <summary>
        /// Identifier of the Appointment for where the prescription is issued.
        /// </summary>
        /// <remarks>Validation: required, must be greater than or equal to 1.</remarks>
        [Required(ErrorMessage = "PatientId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid patient id")]
        public int AppointmentId { get; set; }

    }
}
