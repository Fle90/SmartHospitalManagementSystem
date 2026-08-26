using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class InsurancePlanDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int InsuranceCompanyId { get; set; }
        public string InsuranceCompanyName { get; set; }
        public string CoverageRulesJson { get; set; }
    }
}
