using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class MedicalRecordViewDto
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;

        public List<AppointmentMedicalViewDto> Appointments { get; set; } = new();

    }
}
