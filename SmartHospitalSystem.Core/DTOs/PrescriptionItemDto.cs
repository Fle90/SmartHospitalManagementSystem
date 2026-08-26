using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    /// <summary>
    /// DTO representing a single prescription line item (drug reference).
    /// </summary>
    public class PrescriptionItemDto
    {
        /// <summary>
        /// Identifier of the drug catalog entry to prescribe.
        /// </summary>
        public int DrugCatalogId { get; set; }
        [Range(1, 100, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; } 

        public string Instructions { get; set; }
    }
}
