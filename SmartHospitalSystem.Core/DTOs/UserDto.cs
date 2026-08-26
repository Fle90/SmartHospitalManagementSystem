using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class UserDto
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool isActive { get; set; }
        public string RoleName { get; set; }
        public PatientDto? PatientInfo { get; set; }
        public DoctorDto? DoctorInfo { get; set; }
    }
}
