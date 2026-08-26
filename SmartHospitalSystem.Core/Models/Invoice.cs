using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; }
        public decimal TotalAmount { get; set; }         // Total before insurance
        public decimal InsuranceCoveredAmount { get; set; }
        public decimal AmountToPay { get; set; }         // What patient pays

        public InvoiceStatus InvoiceStatus { get; set; } 

        public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
    }
}
