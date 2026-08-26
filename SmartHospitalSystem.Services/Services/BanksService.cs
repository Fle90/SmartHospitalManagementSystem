using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace SmartHospitalSystem.Services.Services
{
    public class BanksService : IBanksService
    {
        private readonly IRepository<BankProvider> bankRepo;
        private readonly IRepository<BankCard> cardsRepo;
        private readonly IMapper mapper;

        public BanksService(IMapper mapper,IRepository<BankProvider> BankRepo , IRepository<BankCard> CardsRepo
            )
        {
            this.mapper = mapper;
            bankRepo = BankRepo;
            cardsRepo = CardsRepo;
        }
        public async Task<IEnumerable<BankCardsDto>> GetBankCardsAsync(int id)
        {
            var cards = await cardsRepo.GetAllAsync(
               filter: C => C.BankProviderId == id,
               includeFunc: q => q.Include(C => C.BankProvider)
                );

            return mapper.Map<IEnumerable<BankCardsDto>>(cards.Data);
        }

        public async Task<IEnumerable<BankProvider>> GetBanksAsync()
        {
            var banks = await bankRepo.GetAllAsync();

            return banks.Data;
        }
    }
}
