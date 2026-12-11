using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartHospitalSystem.Core.Interfaces;

namespace SmartHospital.Controllers
{
    /// <summary>
    /// Provides endpoints for retrieving banks and the cards associated with each bank.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class BanksController : ControllerBase
    {
        private readonly IBanksService banksService;

        public BanksController(IBanksService banksService)
        {
            this.banksService = banksService;
        }
        /// <summary>
        /// Retrieves all available bank providers.
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetBanksProvider()
        {
            return Ok(await banksService.GetBanksAsync());
        }
        /// <summary>
        /// Retrieves the cards associated with a specific bank.
        /// </summary>
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetCardsByBankId(int id) {
            return Ok(await banksService.GetBankCardsAsync(id));
        }
    }
}
