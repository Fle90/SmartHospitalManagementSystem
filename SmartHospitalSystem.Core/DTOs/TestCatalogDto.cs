using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class TestCatalogDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name Is Required")]
        [StringLength(150, MinimumLength = 2)]
        public string Name { get; set; }
        [StringLength(500)]
        public string? Description { get; set; }
        [Required(ErrorMessage = "Duration Is Required") ]
        [Range(typeof(TimeSpan), "00:01:00", "24:00:00",
        ErrorMessage = "Duration must be at least 1 minute")]
        public TimeSpan Duration { get; set; }
        [Required(ErrorMessage = "Price Is Required")]
        [Range(0.01, 1000000)]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Test Category Id Is Required")]
        [Range(1, int.MaxValue)]
        public int TestCategoryId { get; set; }


    }
}
