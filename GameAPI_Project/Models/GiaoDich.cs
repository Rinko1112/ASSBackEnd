using System;
namespace GameAPI.Models;
public class GiaoDich
{
    public long GiaoDichId { get; set; }
    public Guid NguoiChoiId { get; set; }
    public NguoiChoi? NguoiChoi { get; set; }

    public int? MatHangId { get; set; }
    public MatHang? MatHang { get; set; }

    public int? PhuongTienId { get; set; }
    public PhuongTien? PhuongTien { get; set; }

    public DateTime ThoiGian { get; set; }
    public int GiaThanhToan { get; set; }
}