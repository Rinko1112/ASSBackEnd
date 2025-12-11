namespace GameAPI.Models;
public class CheDoChoi
{
    public int CheDoId { get; set; }
    public string TenCheDo { get; set; } = null!;
    public string? MoTa { get; set; }

    public ICollection<NguoiChoi>? NguoiChois { get; set; }
}