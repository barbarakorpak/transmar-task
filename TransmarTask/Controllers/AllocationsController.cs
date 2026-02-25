using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransmarTask.Data;
using TransmarTask.Models;

namespace TransmarTask.Controllers
{
    public record AllocationRowDto(
      int AllocationId,
      int ProductId,
      string ProductName,
      int AssLineId,
      string AssLineName,
      int Sort,
      int WorkstationId,
      string WorkstationShortName,
      string WorkstationName);

    public record AllocateRequest(int AssLineId, int WorkstationId);

    public record RemoveAllocationsRequest(int[] AllocationIds);

    [ApiController]
    [Route("api/allocations")]
    public class AllocationsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AllocationsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<List<AllocationRowDto>>> Get([FromQuery] int? productId, [FromQuery] int? assLineId)
        {
            var q =
                from a in _db.Allocations
                join l in _db.ALAssLines on a.ALAssLineID equals l.ALAssLineID
                join p in _db.Products on l.ProductID equals p.ProductID
                join w in _db.ALWStations on a.ALWStationID equals w.ALWStationID
                select new AllocationRowDto(
                    a.ALAssLineWStationAllocationID,
                    p.ProductID,
                    p.Name,
                    l.ALAssLineID,
                    l.Name,
                    a.Sort,
                    w.ALWStationID,
                    w.ShortName,
                    w.Name
                );

            if (productId.HasValue) q = q.Where(x => x.ProductId == productId.Value);
            if (assLineId.HasValue) q = q.Where(x => x.AssLineId == assLineId.Value);

            var result = await q
                .OrderBy(x => x.ProductName)
                .ThenBy(x => x.AssLineName)
                .ThenBy(x => x.Sort)
                .ToListAsync();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Allocate([FromBody] AllocateRequest req)
        {
            var exists = await _db.Allocations.AnyAsync(a =>
                a.ALAssLineID == req.AssLineId && a.ALWStationID == req.WorkstationId);

            if (exists) return Conflict("This workstation is already allocated to the selected assembly line.");

            var maxSort = await _db.Allocations
                .Where(a => a.ALAssLineID == req.AssLineId)
                .Select(a => (int?)a.Sort)
                .MaxAsync();

            var nextSort = (maxSort ?? 0) + 1;

            var allocation = new ALAssLineWStationAllocation
            {
                ALAssLineID = req.AssLineId,
                ALWStationID = req.WorkstationId,
                Sort = nextSort
            };

            _db.Allocations.Add(allocation);
            await _db.SaveChangesAsync();

            return Ok(new { allocationId = allocation.ALAssLineWStationAllocationID, sort = allocation.Sort });
        }

        [HttpDelete]
        public async Task<IActionResult> Remove([FromBody] RemoveAllocationsRequest req)
        {
            if (req.AllocationIds is null || req.AllocationIds.Length == 0)
                return BadRequest("No allocation IDs provided.");

            var items = await _db.Allocations
                .Where(a => req.AllocationIds.Contains(a.ALAssLineWStationAllocationID))
                .ToListAsync();

            _db.Allocations.RemoveRange(items);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
