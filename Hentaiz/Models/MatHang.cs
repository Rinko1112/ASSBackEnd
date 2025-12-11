namespace GameAPI.Models;
public class MatHang
{
    public int MatHangId { get; set; }
    public string Ten { get; set; } = null!;
    public string Loai { get; set; } = null!; // 'VuKhi','TrangPhuc','CongCu','VatPham'
    public int GiaDiem { get; set; }
    public string? HinhAnhUrl { get; set; }
    public string? MoTa { get; set; }

    public ICollection<GiaoDich>? GiaoDiches { get; set; }
}