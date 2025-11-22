using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Models;

namespace GameAPI.Controllers;

[ApiController]
[Route("api/nguoi-choi")]
public class NguoiChoiController : ControllerBase
{
    private readonly GameDbContext _db;
    public NguoiChoiController(GameDbContext db) => _db = db;

    [HttpGet("by-che-do")]
    public async Task<IActionResult> LayTheoCheDo([FromQuery] string cheDo)
    {
        var rs = await _db.NguoiChois
            .Include(n => n.CheDoChoi)
            .Where(n => n.CheDoChoi != null && n.CheDoChoi.TenCheDo == cheDo)
            .ToListAsync();
        return Ok(rs);
    }

    [HttpGet("{nguoiChoiId}/co-the-mua")]
    public async Task<IActionResult> MatHangCoTheMua(Guid nguoiChoiId)
    {
        var nguoi = await _db.NguoiChois.FindAsync(nguoiChoiId);
        if (nguoi == null) return NotFound();
        var mh = await _db.MatHangs.Where(m => m.GiaDiem <= nguoi.DiemKinhNghiem).ToListAsync();
        return Ok(mh);
    }

    [HttpPut("{nguoiChoiId}/mat-khau")]
    public async Task<IActionResult> CapNhatMatKhau(Guid nguoiChoiId, [FromBody] string matKhauHash)
    {
        var nguoi = await _db.NguoiChois.FindAsync(nguoiChoiId);
        if (nguoi == null) return NotFound();
        nguoi.MatKhauHash = matKhauHash;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("purchase-count")]
    public async Task<IActionResult> PurchaseCount()
    {
        var q = await _db.NguoiChois
            .Select(n => new {
                n.NguoiChoiId,
                n.MaNguoiChoi,
                n.Ten,
                SoLanMua = _db.GiaoDiches.Count(g => g.NguoiChoiId == n.NguoiChoiId)
            })
            .ToListAsync();
        return Ok(q);
    }
}