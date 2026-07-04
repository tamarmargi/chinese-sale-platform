using CatalogService.Data;
using CatalogService.DTOs;
using CatalogService.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace CatalogService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GiftController : ControllerBase
    {
        private readonly CatalogDbContext _context;

        public GiftController(CatalogDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GiftDto>>> GetAll()
        {
            var gifts = await _context.Gifts.Find(g => true).ToListAsync();
            var giftDtos = gifts.Select(g => new GiftDto
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description,
                ImageUrl = g.ImageUrl,
                Category = new CategorySnapshotDto { Id = g.Category.Id, Name = g.Category.Name },
                Donor = new DonorSnapshotDto { Id = g.Donor.Id, Name = g.Donor.Name },
                WinnerId = g.WinnerId,
                IsDrawn = g.IsDrawn
            });
            return Ok(giftDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GiftDto>> GetById(string id)
        {
            var gift = await _context.Gifts.Find(g => g.Id == id).SingleOrDefaultAsync();
            if (gift == null)
            {
                return NotFound();
            }
            var giftDto = new GiftDto
            {
                Id = gift.Id,
                Name = gift.Name,
                Description = gift.Description,
                ImageUrl = gift.ImageUrl,
                Category = new CategorySnapshotDto { Id = gift.Category.Id, Name = gift.Category.Name },
                Donor = new DonorSnapshotDto { Id = gift.Donor.Id, Name = gift.Donor.Name },
                WinnerId = gift.WinnerId,
                IsDrawn = gift.IsDrawn
            };
            return Ok(giftDto);
        }

        [HttpPost]
        public async Task<ActionResult<GiftDto>> Create(GiftCreateDto createDto)
        {
            var category = await _context.Categories.Find(c => c.Id == createDto.CategoryId).SingleOrDefaultAsync();
            if (category == null)
            {
                return BadRequest("Invalid CategoryId");
            }

            var donor = await _context.Donors.Find(d => d.Id == createDto.DonorId).SingleOrDefaultAsync();
            if (donor == null)
            {
                return BadRequest("Invalid DonorId");
            }

            var gift = new Gift
            {
                Name = createDto.Name,
                Description = createDto.Description,
                ImageUrl = createDto.ImageUrl,
                Category = new CategorySnapshot { Id = category.Id, Name = category.Name },
                Donor = new DonorSnapshot { Id = donor.Id, Name = donor.Name },
                IsDrawn = false,
                WinnerId = null
            };

            await _context.Gifts.InsertOneAsync(gift);

            var giftDto = new GiftDto
            {
                Id = gift.Id,
                Name = gift.Name,
                Description = gift.Description,
                ImageUrl = gift.ImageUrl,
                Category = new CategorySnapshotDto { Id = gift.Category.Id, Name = gift.Category.Name },
                Donor = new DonorSnapshotDto { Id = gift.Donor.Id, Name = gift.Donor.Name },
                WinnerId = gift.WinnerId,
                IsDrawn = gift.IsDrawn
            };

            return CreatedAtAction(nameof(GetById), new { id = gift.Id }, giftDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, GiftCreateDto updateDto)
        {
            var gift = await _context.Gifts.Find(g => g.Id == id).SingleOrDefaultAsync();
            if (gift == null)
            {
                return NotFound();
            }

            var category = await _context.Categories.Find(c => c.Id == updateDto.CategoryId).SingleOrDefaultAsync();
            if (category == null)
            {
                return BadRequest("Invalid CategoryId");
            }

            var donor = await _context.Donors.Find(d => d.Id == updateDto.DonorId).SingleOrDefaultAsync();
            if (donor == null)
            {
                return BadRequest("Invalid DonorId");
            }

            var updatedGift = new Gift
            {
                Id = gift.Id,
                Name = updateDto.Name,
                Description = updateDto.Description,
                ImageUrl = updateDto.ImageUrl,
                Category = new CategorySnapshot { Id = category.Id, Name = category.Name },
                Donor = new DonorSnapshot { Id = donor.Id, Name = donor.Name },
                IsDrawn = gift.IsDrawn,
                WinnerId = gift.WinnerId
            };

            await _context.Gifts.ReplaceOneAsync(g => g.Id == id, updatedGift);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _context.Gifts.DeleteOneAsync(g => g.Id == id);
            if (result.DeletedCount == 0)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
