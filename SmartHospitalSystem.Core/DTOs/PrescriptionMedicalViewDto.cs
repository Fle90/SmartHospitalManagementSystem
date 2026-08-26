using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class PrescriptionMedicalViewDto
    {
        public int PrescriptionId { get; set; }
        public DateTime DateIssued { get; set; }
        public PrescriptionStatus Status { get; set; }

        public List<PrescriptionItemMedicalViewDto> Items { get; set; } = new();
    }
}
