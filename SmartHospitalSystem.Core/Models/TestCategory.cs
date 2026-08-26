using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Models
{
    public class TestCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<TestCatalog> TestCatalogs { get; set; } = new List<TestCatalog>();
    }
}
