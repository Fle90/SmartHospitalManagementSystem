using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class PaymentDto
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public string TransactionNumber { get; set; }
        public string Notes { get; set; }
    }
}
