using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Models
{
    public class BankProvider
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<BankCard> Cards { get; set; } = new List<BankCard>();
    }
}
