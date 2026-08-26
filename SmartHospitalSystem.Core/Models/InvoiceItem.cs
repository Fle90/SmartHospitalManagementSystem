using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Models
{
    public class InvoiceItem
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; }

        public InvoiceItemType ItemType { get; set; } // Appointment, LabTest, Drug
        public string ItemName { get; set; }

        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; } = 1;
        public decimal Subtotal { get; set; }

        public decimal InsurancePercentage { get; set; }
        public decimal InsuranceAmount { get; set; }
        public decimal PatientAmount { get; set; }

        public int? TestOrderId { get; set; }
        public TestOrder? TestOrder { get; set; }
    }
}
