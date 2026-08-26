using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class TestCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IEnumerable<TestCatalogDto> Tests { get; set; } = new List<TestCatalogDto>();
    }
}
