using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class DrugCatalogDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Trade name is required")]
        [StringLength(150, ErrorMessage = "Trade name cannot exceed 150 characters")]
        public string TradeName { get; set; }
        [Required(ErrorMessage = "Generic name is required")]
        [StringLength(150, ErrorMessage = "Generic name cannot exceed 150 characters")]
        public string GenericName { get; set; }
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
        [Required(ErrorMessage = "Manufacturer is required")]
        [StringLength(150, ErrorMessage = "Manufacturer cannot exceed 150 characters")]
        public string Manufacturer { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative")]
        public int StockQuantity { get; set; }
        [Required(ErrorMessage = "Expiry date is required")]
        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; }
        [Range(0.01, 1000000, ErrorMessage = "Price must be greater than zero")]
        public decimal Price { get; set; }

    }
}
