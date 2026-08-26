using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class ConfirmEmailDto
    {
        public string userId { get; set; } 
        public string token { get; set; }
    }
}
