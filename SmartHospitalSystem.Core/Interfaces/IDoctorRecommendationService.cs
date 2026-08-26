using SmartHospitalSystem.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public interface IDoctorRecommendationService
    {
        public Task<AiRecommendationResponseDto> GetRecommendedDoctorAsync(string input);
    }
}
