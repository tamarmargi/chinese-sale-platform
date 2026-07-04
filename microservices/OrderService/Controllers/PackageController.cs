using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.DTOs;
using OrderService.Models;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PackageController : ControllerBase
    {
        private readonly OrdersDbContext _context;

        public PackageController(OrdersDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PackageDto>>> GetAll()
        {
            var packages = await _context.Packages.ToListAsync();
            var packageDtos = packages.Select(p => new PackageDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Quantity = p.Quantity
            });
            return Ok(packageDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PackageDto>> GetById(int id)
        {
            var p = await _context.Packages.FindAsync(id);
            if (p == null)
            {
                return NotFound();
            }
            var packageDto = new PackageDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Quantity = p.Quantity
            };
            return Ok(packageDto);
        }

        [HttpPost]
        public async Task<ActionResult<PackageDto>> Create(PackageCreateDto createDto)
        {
            var package = new Package
            {
                Name = createDto.Name,
                Description = createDto.Description,
                Price = createDto.Price,
                Quantity = createDto.Quantity
            };

            _context.Packages.Add(package);
            await _context.SaveChangesAsync();

            var packageDto = new PackageDto
            {
                Id = package.Id,
                Name = package.Name,
                Description = package.Description,
                Price = package.Price,
                Quantity = package.Quantity
            };

            return CreatedAtAction(nameof(GetById), new { id = package.Id }, packageDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PackageCreateDto updateDto)
        {
            var package = await _context.Packages.FindAsync(id);
            if (package == null)
            {
                return NotFound();
            }

            package.Name = updateDto.Name;
            package.Description = updateDto.Description;
            package.Price = updateDto.Price;
            package.Quantity = updateDto.Quantity;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var package = await _context.Packages.FindAsync(id);
            if (package == null)
            {
                return NotFound();
            }

            _context.Packages.Remove(package);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
