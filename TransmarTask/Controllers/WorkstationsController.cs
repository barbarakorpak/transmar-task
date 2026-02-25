using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransmarTask.Data;
using TransmarTask.Models;

namespace TransmarTask.Controllers
{

    [ApiController]
    [Route("api/workstations")]
    public class WorkstationsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public WorkstationsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<List<ALWStation>>> Get() =>
            await _db.ALWStations.OrderBy(w => w.ShortName).ToListAsync();

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ALWStation>> GetById(int id)
        {
            var item = await _db.ALWStations.FindAsync(id);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<ALWStation>> Create(ALWStation dto)
        {
            _db.ALWStations.Add(dto);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = dto.ALWStationID }, dto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ALWStation dto)
        {
            var item = await _db.ALWStations.FindAsync(id);
            if (item is null) return NotFound();

            item.Name = dto.Name;
            item.ShortName = dto.ShortName;
            item.PCName = dto.PCName;
            item.AutoStart = dto.AutoStart;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.ALWStations.FindAsync(id);
            if (item is null) return NotFound();

            _db.ALWStations.Remove(item);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
