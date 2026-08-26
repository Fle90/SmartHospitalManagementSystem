using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveAsync(IFormFile file);
    }
}
