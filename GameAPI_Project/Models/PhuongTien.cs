namespace GameAPI.Models;
public class PhuongTien
{
    public int PhuongTienId { get; set; }
    public string Ten { get; set; } = null!;
    public int GiaDiem { get; set; }
    public string? MoTa { get; set; }
}