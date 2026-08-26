using AutoMapper;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Services.Mapping
{
    public class BanksProfile:Profile
    {
        public BanksProfile() 
        {
            CreateMap<BankCard,BankCardsDto>();

            CreateMap<BankCardsDto, BankCard>();
        }
    }
}
