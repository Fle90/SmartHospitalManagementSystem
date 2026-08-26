using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    /// <summary>
    /// DTO representing a created prescription with metadata and items.
    /// </summary>
    public class PrescriptionDto
    {
        /// <summary>
        /// Prescription identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Identifier of the patient for whom the prescription was created.
        /// </summary>
        public int PatientId { get; set; }

        /// <summary>
        /// Full patient name for display purposes.
        /// </summary>
        public string PatientName { get; set; }

        /// <summary>
        /// Identifier of the prescribing doctor.
        /// </summary>
        public int DoctorId { get; set; }

        /// <summary>
        /// Full doctor name for display purposes.
        /// </summary>
        public string DoctorName { get; set; }

        /// <summary>
        /// Date when the prescription was issued.
        /// </summary>
        public DateTime DateIssued { get; set; }

        public PrescriptionStatus Status { get; set; }

        /// <summary>
        /// Line items included in the prescription.
        /// </summary>
        public List<PrescriptionItemDto> PrescriptionItems { get; set; } = new List<PrescriptionItemDto>();
    }
}
