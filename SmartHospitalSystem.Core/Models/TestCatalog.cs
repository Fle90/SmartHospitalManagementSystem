using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Models
{
    public class TestCatalog
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public TimeSpan Duration { get; set; }
        public decimal Price { get; set; }
        public int TestCategoryId { get; set; }
        public TestCategory TestCategory { get; set; }
    }
}
