using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaffleService.Data;
using RaffleService.DTOs;
using RaffleService.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RaffleService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DrawController : ControllerBase
    {
        private readonly RaffleDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public DrawController(RaffleDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost]
        public async Task<ActionResult<WinnerDto>> DrawWinner(DrawDto drawDto)
        {
            var tickets = await _context.Tickets
                .Where(t => t.GiftId == drawDto.GiftId)
                .ToListAsync();

            if (tickets.Count == 0)
            {
                return NotFound("No tickets found for this gift.");
            }

            var allEntries = tickets.SelectMany(t => Enumerable.Repeat(t.PurchaseId, t.Quantity)).ToList();

            var random = new Random();
            var winningEntryIndex = random.Next(allEntries.Count);
            var winningPurchaseId = allEntries[winningEntryIndex];

            // In a real-world scenario, you would get the user ID from the OrderService
            // and then the user details from the IdentityService.
            // For now, we'll just assume the purchase ID is the user ID.
            var winner = new WinnerDto
            {
                GiftId = drawDto.GiftId,
                UserId = winningPurchaseId.ToString() // Placeholder
            };

            // Here you would call the CatalogService to update the gift with the winner
            // var client = _httpClientFactory.CreateClient();
            // await client.PutAsJsonAsync($"http://catalogservice/api/gift/{drawDto.GiftId}/winner", winner);

            return Ok(winner);
        }
    }
}
