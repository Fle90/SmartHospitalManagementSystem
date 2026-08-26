using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Models
{

        public class InsuranceCompany
    {
            public int Id { get; set; }
            public string Name { get; set; }

            public ICollection<InsurancePlan> Plans { get; set; }
        }

    
}
