using CatalogService.Data;
using CatalogService.DTOs;
using CatalogService.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace CatalogService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly CatalogDbContext _context;

        public CategoryController(CatalogDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
        {
            var categories = await _context.Categories.Find(c => true).ToListAsync();
            var categoryDtos = categories.Select(c => new CategoryDto { Id = c.Id, Name = c.Name, Description = c.Description });
            return Ok(categoryDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetById(string id)
        {
            var category = await _context.Categories.Find(c => c.Id == id).SingleOrDefaultAsync();
            if (category == null)
            {
                return NotFound();
            }
            var categoryDto = new CategoryDto { Id = category.Id, Name = category.Name, Description = category.Description };
            return Ok(categoryDto);
        }

        [HttpPost]
        public async Task<ActionResult<CategoryDto>> Create(CategoryCreateDto createDto)
        {
            var category = new Category
            {
                Name = createDto.Name,
                Description = createDto.Description
            };
            await _context.Categories.InsertOneAsync(category);
            var categoryDto = new CategoryDto { Id = category.Id, Name = category.Name, Description = category.Description };
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, categoryDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, CategoryCreateDto updateDto)
        {
            var category = await _context.Categories.Find(c => c.Id == id).SingleOrDefaultAsync();
            if (category == null)
            {
                return NotFound();
            }
            var updatedCategory = new Category
            {
                Id = category.Id,
                Name = updateDto.Name,
                Description = updateDto.Description
            };
            await _context.Categories.ReplaceOneAsync(c => c.Id == id, updatedCategory);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _context.Categories.DeleteOneAsync(c => c.Id == id);
            if (result.DeletedCount == 0)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
