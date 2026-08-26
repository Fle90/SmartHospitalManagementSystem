using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SmartHospitalSystem.Core.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; }
        
        
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; }

        public string TransactionNumber { get; set; }

        public int? BankCardId { get; set; }
        public BankCard BankCard { get; set; }

        public string Notes { get; set; }
    }
}
