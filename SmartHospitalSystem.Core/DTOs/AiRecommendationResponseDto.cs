using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class AiRecommendationResponseDto
    {
        public bool IsValidMedicalInput { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }
}
