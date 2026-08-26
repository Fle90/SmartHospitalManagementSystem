using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Models
{
    public class DrugCatalog
    {
        public int Id { get; set; }
        public string TradeName { get; set; }
        public string GenericName { get; set; }
        public string Description { get; set; }
        public string Manufacturer { get; set; }
        public int StockQuantity { get; set; }
        public DateTime ExpiryDate { get; set; }
        public decimal Price { get; set; }
        public ICollection<PrescriptionItem> PrescriptionItems { get; set; } = new List<PrescriptionItem>();

    }
}
