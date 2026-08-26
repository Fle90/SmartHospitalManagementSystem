using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class TestOrderDto
    {
        public int Id { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int TestCatalogId { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int DoctorId { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int PatientId { get; set; }
        public int? AppointmentId { get; set; }
        public DateTime OrderedOn { get; set; }

    }
}
