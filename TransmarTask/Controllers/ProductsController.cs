using Microsoft.AspNetCore.Mvc;
using TransmarTask.Data;
using TransmarTask.Models;
using Microsoft.EntityFrameworkCore;

namespace TransmarTask.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProductsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<List<Product>>> Get() =>
            await _db.Products.OrderBy(p => p.Name).ToListAsync();

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var item = await _db.Products.FindAsync(id);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<Product>> Create(Product dto)
        {
            _db.Products.Add(dto);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = dto.ProductID }, dto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Product dto)
        {
            var item = await _db.Products.FindAsync(id);
            if (item is null) return NotFound();

            item.Name = dto.Name;
            item.Active = dto.Active;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.Products.FindAsync(id);
            if (item is null) return NotFound();

            _db.Products.Remove(item);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
