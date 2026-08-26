using Microsoft.AspNetCore.Http;
using SmartHospitalSystem.Core.Models.Enums;
using System.ComponentModel.DataAnnotations;


namespace SmartHospitalSystem.Core.DTOs
{
    /// <summary>
    /// DTO used to upload a test result from the laboratory.
    /// </summary>
    public class TestResultUploadDto
    {
        /// <summary>
        /// Identifier of the test order to which this result belongs.
        /// </summary>
        /// <remarks>Validation: required.</remarks>
        [Required]
        public int TestOrderId { get; set; }

        /// <summary>
        /// Type of the test result.
        /// </summary>
        /// <remarks>Validation: required. Indicates how the result payload should be interpreted.</remarks>
        [Required]
        public TestResultType ResultType { get; set; }

        /// <summary>
        /// Numeric value when <see cref="ResultType"/> is numeric.
        /// </summary>
        public decimal? NumericValue { get; set; }

        /// <summary>
        /// Unit for the numeric value (e.g., "mmol/L").
        /// </summary>
        public string? Unit { get; set; }

        /// <summary>
        /// Textual result value for text-based results.
        /// </summary>
        public string? TextValue { get; set; }

        /// <summary>
        /// Optional file upload for image or file result types.
        /// </summary>
        public IFormFile? File { get; set; }


    }
}
