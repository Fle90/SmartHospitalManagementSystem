using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class BookAppointmentDto
    {
        
        public int DoctorId { get; set; }
        public string? PreferredDateTime { get; set; }
    }
}
