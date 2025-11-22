using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Models;

namespace GameAPI.Controllers;

[ApiController]
[Route("api/mat-hang")]
public class MatHangController : ControllerBase
{
    private readonly GameDbContext _db;
    public MatHangController(GameDbContext db) => _db = db;

    [HttpGet("all")]
    public async Task<IActionResult> LayTatCa()
    {
        var items = await _db.MatHangs.ToListAsync();
        return Ok(items);
    }

    [HttpGet("vu-khi")]
    public async Task<IActionResult> LayVuKhi([FromQuery] int minGia = 100)
    {
        var result = await _db.MatHangs
            .Where(m => m.Loai == "VuKhi" && m.GiaDiem > minGia)
            .ToListAsync();
        return Ok(result);
    }

    [HttpGet("search")]
    public async Task<IActionResult> TimKiem([FromQuery] string? tuKhoa, [FromQuery] int? maxGia)
    {
        var q = _db.MatHangs.AsQueryable();
        if (!string.IsNullOrWhiteSpace(tuKhoa))
            q = q.Where(m => m.Ten.Contains(tuKhoa));
        if (maxGia.HasValue)
            q = q.Where(m => m.GiaDiem <= maxGia.Value);
        return Ok(await q.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Them([FromBody] MatHang mh)
    {
        _db.MatHangs.Add(mh);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(LayTatCa), new { id = mh.MatHangId }, mh);
    }

    [HttpGet("top-bought")]
    public async Task<IActionResult> TopBought([FromQuery] int top = 10)
    {
        var q = await _db.GiaoDiches
            .Where(g => g.MatHangId != null)
            .GroupBy(g => g.MatHangId)
            .Select(g => new { MatHangId = g.Key, SoLan = g.Count() })
            .OrderByDescending(x => x.SoLan)
            .Take(top)
            .ToListAsync();

        var join = from t in q
                   join m in _db.MatHangs on t.MatHangId equals m.MatHangId
                   select new { m.MatHangId, m.Ten, t.SoLan };

        return Ok(join);
    }
}