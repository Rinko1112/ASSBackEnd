using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Models;

namespace GameAPI.Controllers;

[ApiController]
[Route("api/giao-dich")]
public class GiaoDichController : ControllerBase
{
    private readonly GameDbContext _db;
    public GiaoDichController(GameDbContext db) => _db = db;

    [HttpGet("by-player")]
    public async Task<IActionResult> LayTheoNguoiChoi([FromQuery] string maNguoiChoi)
    {
        var nguoi = await _db.NguoiChois.FirstOrDefaultAsync(n => n.MaNguoiChoi == maNguoiChoi);
        if (nguoi == null) return NotFound();

        var ds = await _db.GiaoDiches
            .Where(g => g.NguoiChoiId == nguoi.NguoiChoiId)
            .OrderByDescending(g => g.ThoiGian)
            .Include(g => g.MatHang)
            .Include(g => g.PhuongTien)
            .ToListAsync();

        return Ok(ds);
    }

    [HttpPost]
    public async Task<IActionResult> TaoGiaoDich([FromBody] GiaoDich dto)
    {
        // Basic validation: must have either MatHangId or PhuongTienId
        if ((dto.MatHangId == null && dto.PhuongTienId == null) || (dto.MatHangId != null && dto.PhuongTienId != null))
            return BadRequest("Giao dịch phải chứa MatHangId OR PhuongTienId (không cả hai).");

        dto.ThoiGian = DateTime.UtcNow;
        _db.GiaoDiches.Add(dto);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(LayTheoNguoiChoi), new { maNguoiChoi = _db.NguoiChois.FirstOrDefault(n => n.NguoiChoiId == dto.NguoiChoiId)?.MaNguoiChoi }, dto);
    }
}