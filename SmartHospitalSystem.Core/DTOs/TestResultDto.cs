using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    /// <summary>
    /// DTO that represents a stored test result.
    /// </summary>
    public class TestResultDto
    {
        /// <summary>
        /// Result identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The type of test result (Numeric, Text, Image, File).
        /// </summary>
        public TestResultType ResultType { get; set; }

        /// <summary>
        /// Numeric value for numeric results; null for non-numeric types.
        /// </summary>
        public decimal? NumericValue { get; set; }

        /// <summary>
        /// Unit string for numeric results (e.g., "mg/dL").
        /// </summary>
        public string? Unit { get; set; }

        /// <summary>
        /// File URL for image/file-based results.
        /// </summary>
        public string? FileUrl { get; set; }

        /// <summary>
        /// Textual value for text-based results.
        /// </summary>
        public string? TextValue { get; set; }

        /// <summary>
        /// Timestamp when the result was uploaded.
        /// </summary>
        public DateTime UploadedAt { get; set; }

        /// <summary>
        /// Identifier of the user who uploaded the result.
        /// </summary>
        public string UploadedById { get; set; }

        /// <summary>
        /// Associated test order identifier.
        /// </summary>
        public int TestOrderId { get; set; }
    }
}
