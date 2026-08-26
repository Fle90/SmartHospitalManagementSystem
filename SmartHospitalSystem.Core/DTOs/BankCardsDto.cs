using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class BankCardsDto
    {
        public int Id { get; set; }
        public string CardNumber { get; set; }
        public string HolderName { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int CVV { get; set; }

        public decimal Balance { get; set; }

        public int BankProviderId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
