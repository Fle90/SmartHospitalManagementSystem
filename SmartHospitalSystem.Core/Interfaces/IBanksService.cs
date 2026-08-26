using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public interface IBanksService
    {
        public Task<IEnumerable<BankProvider>> GetBanksAsync();
        
        public Task<IEnumerable<BankCardsDto>> GetBankCardsAsync(int id);

    }
}
