using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Models
{
    public class InsurancePlan
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int InsuranceCompanyId { get; set; }
        public InsuranceCompany InsuranceCompany { get; set; }

        
        public string CoverageRulesJson { get; set; }
        // {
        //"appointment": {
        //  "coveragePercent": .8},
        //"labTests": {
        //  "coveragePercent": .7},
        //"medication": {
        //  "coveragePercent": .6}

    }

}

