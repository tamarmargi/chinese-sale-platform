using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaffleService.Data;
using RaffleService.DTOs;
using RaffleService.Models;

namespace RaffleService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketController : ControllerBase
    {
        private readonly RaffleDbContext _context;

        public TicketController(RaffleDbContext context)
        {
            _context = context;
        }

        [HttpGet("gift/{giftId}")]
        public async Task<ActionResult<IEnumerable<TicketDto>>> GetTicketsByGift(int giftId)
        {
            var tickets = await _context.Tickets
                .Where(t => t.GiftId == giftId)
                .ToListAsync();

            var ticketDtos = tickets.Select(t => new TicketDto
            {
                Id = t.Id,
                GiftId = t.GiftId,
                PurchaseId = t.PurchaseId,
                Quantity = t.Quantity
            });

            return Ok(ticketDtos);
        }

        [HttpPost]
        public async Task<ActionResult<TicketDto>> CreateTicket(TicketCreateDto createDto)
        {
            var ticket = new Ticket
            {
                GiftId = createDto.GiftId,
                PurchaseId = createDto.PurchaseId,
                Quantity = createDto.Quantity
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            var ticketDto = new TicketDto
            {
                Id = ticket.Id,
                GiftId = ticket.GiftId,
                PurchaseId = ticket.PurchaseId,
                Quantity = ticket.Quantity
            };

            return Ok(ticketDto);
        }
    }
}
