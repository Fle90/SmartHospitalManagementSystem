using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class InvoiceItemDto
    {
        public int Id { get; set; }
            public InvoiceItemType ItemType { get; set; } // Appointment, LabTest, Drug
            public string ItemName { get; set; }
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
            public decimal Subtotal { get; set; }
            public decimal InsuranceAmount { get; set; }
            public decimal PatientAmount { get; set; }
    }
}
