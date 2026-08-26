using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Models
{
    public class TestResult
    {
        public int Id { get; set; }
        public TestResultType ResultType { get; set; }
        public decimal? NumericValue { get; set; }
        public string? Unit { get; set; }
        public string? FileUrl { get; set; }
        public string? TextValue { get; set; }
        public DateTime UploadedAt { get; set; }
        public string UploadedById {get; set;  }
        public int TestOrderId { get; set; }
        public TestOrder TestOrder { get; set; }

    }
}
