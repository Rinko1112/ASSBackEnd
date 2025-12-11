using System;
namespace GameAPI.Models;
public class NguoiChoi
{
    public Guid NguoiChoiId { get; set; }
    public string MaNguoiChoi { get; set; } = null!;
    public string Ten { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string MatKhauHash { get; set; } = null!;
    public int DiemKinhNghiem { get; set; }
    public int CheDoId { get; set; }
    public CheDoChoi? CheDoChoi { get; set; }

    public ICollection<GiaoDich>? GiaoDiches { get; set; }
}