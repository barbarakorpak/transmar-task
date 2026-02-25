using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransmarTask.Data;
using TransmarTask.Models;

namespace TransmarTask.Controllers
{
    [ApiController]
    [Route("api/assembly-lines")]
    public class AssemblyLinesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AssemblyLinesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<List<ALAssLine>>> Get([FromQuery] int? productId)
        {
            var q = _db.ALAssLines.AsQueryable();

            if (productId.HasValue)
                q = q.Where(x => x.ProductID == productId.Value);

            return await q.OrderBy(x => x.Name).ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ALAssLine>> GetById(int id)
        {
            var item = await _db.ALAssLines.FindAsync(id);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<ALAssLine>> Create(ALAssLine dto)
        {
            _db.ALAssLines.Add(dto);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = dto.ALAssLineID }, dto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ALAssLine dto)
        {
            var item = await _db.ALAssLines.FindAsync(id);
            if (item is null) return NotFound();

            item.ProductID = dto.ProductID;
            item.Name = dto.Name;
            item.Status = dto.Status;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.ALAssLines.FindAsync(id);
            if (item is null) return NotFound();

            _db.ALAssLines.Remove(item);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
