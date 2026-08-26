using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;
namespace SmartHospitalSystem.Core.Models
{
    public class ApplicationUser:IdentityUser
    {
        public bool IsActive { get; set; } = true;
        public Patient PatientProfile { get; set; }
        public Doctor DoctorProfile { get; set; }
    }
}
