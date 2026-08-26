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
        /// <returns>A list of available banks.</returns>
        /// <response code="200">Banks were retrieved successfully.</response>
        /// <response code="401">The user is not authenticated.</response>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetBanksProvider()
        {
            return Ok(await banksService.GetBanksAsync());
        }
        /// <summary>
        /// Retrieves the cards associated with a specific bank.
        /// </summary>
        /// <param name="id">The unique identifier of the bank.</param>
        /// <returns>A list of cards associated with the specified bank.</returns>
        /// <response code="200">The bank cards were retrieved successfully.</response>
        /// <response code="401">The user is not authenticated.</response>
        /// <response code="404">The specified bank was not found.</response>
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetCardsByBankId(int id) {
            return Ok(await banksService.GetBankCardsAsync(id));
        }
    }
}
