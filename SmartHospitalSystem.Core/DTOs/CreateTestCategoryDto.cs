using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    /// <summary>
    /// Data transfer object used to create or return a laboratory test category.
    /// </summary>
    public class CreateTestCategoryDto
    {
        /// <summary>
        /// Name of the test category.
        /// </summary>
        [Required(ErrorMessage = "Name Is Required")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }
    }
}
