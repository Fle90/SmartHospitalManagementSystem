using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Models
{
    public  class PrescriptionItem
    {
        public int Quantity { get; set; } 
        public string Instructions { get; set; }
        public int DrugCatalogId { get; set; }
        public DrugCatalog DrugCatalog { get; set; }
        public int PrescriptionId { get; set; }
        public Prescription Prescription { get; set; }
         

    }
}
