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
        private static string MaskCardNumber(string number) =>
            string.IsNullOrEmpty(number) || number.Length < 4
                ? "****"
                : "**** **** **** " + number.Substring(number.Length - 4);

        public BanksProfile() 
        {
            CreateMap<BankCard, BankCardsDto>()
                .ForMember(d => d.CardNumber, o => o.MapFrom(s => MaskCardNumber(s.CardNumber)));
        }
    }
}
