using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class SpecializationDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int DoctorCount { get; set; }
        public List<string> DoctorName { get; set; } = new List<string>();

    }
}
