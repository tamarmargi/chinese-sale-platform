using CatalogService.Data;
using CatalogService.DTOs;
using CatalogService.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace CatalogService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonorController : ControllerBase
    {
        private readonly CatalogDbContext _context;

        public DonorController(CatalogDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DonorDto>>> GetAll()
        {
            var donors = await _context.Donors.Find(d => true).ToListAsync();
            var donorDtos = donors.Select(d => new DonorDto { Id = d.Id, Name = d.Name, Email = d.Email, LogoUrl = d.LogoUrl, PhoneNumber = d.PhoneNumber });
            return Ok(donorDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DonorDto>> GetById(string id)
        {
            var donor = await _context.Donors.Find(d => d.Id == id).SingleOrDefaultAsync();
            if (donor == null)
            {
                return NotFound();
            }
            var donorDto = new DonorDto { Id = donor.Id, Name = donor.Name, Email = donor.Email, LogoUrl = donor.LogoUrl, PhoneNumber = donor.PhoneNumber };
            return Ok(donorDto);
        }

        [HttpPost]
        public async Task<ActionResult<DonorDto>> Create(DonorCreateDto createDto)
        {
            var donor = new Donor
            {
                Name = createDto.Name,
                Email = createDto.Email,
                LogoUrl = createDto.LogoUrl,
                PhoneNumber = createDto.PhoneNumber
            };
            await _context.Donors.InsertOneAsync(donor);
            var donorDto = new DonorDto { Id = donor.Id, Name = donor.Name, Email = donor.Email, LogoUrl = donor.LogoUrl, PhoneNumber = donor.PhoneNumber };
            return CreatedAtAction(nameof(GetById), new { id = donor.Id }, donorDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, DonorCreateDto updateDto)
        {
            var donor = await _context.Donors.Find(d => d.Id == id).SingleOrDefaultAsync();
            if (donor == null)
            {
                return NotFound();
            }
            var updatedDonor = new Donor
            {
                Id = donor.Id,
                Name = updateDto.Name,
                Email = updateDto.Email,
                LogoUrl = updateDto.LogoUrl,
                PhoneNumber = updateDto.PhoneNumber
            };
            await _context.Donors.ReplaceOneAsync(d => d.Id == id, updatedDonor);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _context.Donors.DeleteOneAsync(d => d.Id == id);
            if (result.DeletedCount == 0)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
