using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class PrescriptionItemMedicalViewDto
    {
        public int Id { get; set; }
        public string TradeName { get; set; } = string.Empty;
        public string GenericName { get; set; } = string.Empty ;
        public int? Quantity { get; set; }
        public string? Instructions { get; set; }
    }
}
