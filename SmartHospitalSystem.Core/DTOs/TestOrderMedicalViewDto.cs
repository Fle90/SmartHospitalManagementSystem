using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class TestOrderMedicalViewDto
    {
        public int TestOrderId { get; set; }
        public string TestName { get; set; } = string.Empty;
        public TestOrderStatus Status { get; set; }
        public DateTime OrderedOn { get; set; }
        public TestResultDto? Result { get; set; }
    }
}
