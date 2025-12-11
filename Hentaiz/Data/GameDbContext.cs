using Microsoft.EntityFrameworkCore;
using GameAPI.Models;

namespace GameAPI.Data;

public class GameDbContext : DbContext
{
    public GameDbContext(DbContextOptions<GameDbContext> options) : base(options) { }

    public DbSet<NguoiChoi> NguoiChois => Set<NguoiChoi>();
    public DbSet<CheDoChoi> CheDoChois => Set<CheDoChoi>();
    public DbSet<MatHang> MatHangs => Set<MatHang>();
    public DbSet<PhuongTien> PhuongTiens => Set<PhuongTien>();
    public DbSet<GiaoDich> GiaoDiches => Set<GiaoDich>();
}

public static class DbSeeder
{
    public static void Seed(GameDbContext db)
    {
        if (db.CheDoChois.Any()) return; // already seeded

        var chedos = new[]
        {
            new CheDoChoi { TenCheDo = "Sinh tồn", MoTa = "Chế độ sinh tồn" },
            new CheDoChoi { TenCheDo = "Sáng tạo", MoTa = "Chế độ sáng tạo" },
            new CheDoChoi { TenCheDo = "Phiêu lưu", MoTa = "Chế độ phiêu lưu" },
            new CheDoChoi { TenCheDo = "Khán giả", MoTa = "Chế độ xem" },
            new CheDoChoi { TenCheDo = "Minigame", MoTa = "Chế độ mini" }
        };
        db.CheDoChois.AddRange(chedos);
        db.SaveChanges();

        var player1Id = Guid.NewGuid();
        var player2Id = Guid.NewGuid();
        var player3Id = Guid.NewGuid();
        var player4Id = Guid.NewGuid();
        var player5Id = Guid.NewGuid();

        var players = new[]
        {
            new NguoiChoi { NguoiChoiId = player1Id, MaNguoiChoi = "PLR001", Ten = "Trung", Email = "trung@example.com", MatKhauHash = "hash1", DiemKinhNghiem = 1200, CheDoId = 1 },
            new NguoiChoi { NguoiChoiId = player2Id, MaNguoiChoi = "PLR002", Ten = "Lan", Email = "lan@example.com", MatKhauHash = "hash2", DiemKinhNghiem = 450, CheDoId = 2 },
            new NguoiChoi { NguoiChoiId = player3Id, MaNguoiChoi = "PLR003", Ten = "An", Email = "an@example.com", MatKhauHash = "hash3", DiemKinhNghiem = 80, CheDoId = 1 },
            new NguoiChoi { NguoiChoiId = player4Id, MaNguoiChoi = "PLR004", Ten = "Mai", Email = "mai@example.com", MatKhauHash = "hash4", DiemKinhNghiem = 600, CheDoId = 3 },
            new NguoiChoi { NguoiChoiId = player5Id, MaNguoiChoi = "PLR005", Ten = "Minh", Email = "minh@example.com", MatKhauHash = "hash5", DiemKinhNghiem = 300, CheDoId = 1 }
        };
        db.NguoiChois.AddRange(players);
        db.SaveChanges();

        var resources = new[]
        {
            new MatHang { Ten = "Kiếm Sắt", Loai = "VuKhi", GiaDiem = 150, MoTa = "Vũ khí cơ bản" },
            new MatHang { Ten = "Giáp KimCương", Loai = "TrangPhuc", GiaDiem = 450, MoTa = "Giáp từ kim cương" },
            new MatHang { Ten = "Búa", Loai = "CongCu", GiaDiem = 80, MoTa = "Dụng cụ phá đá" },
            new MatHang { Ten = "Kim Cương (Túi)", Loai = "VatPham", GiaDiem = 300, MoTa = "Vật phẩm kim cương" },
            new MatHang { Ten = "Kiếm Kim Cương", Loai = "VuKhi", GiaDiem = 1200, MoTa = "Vũ khí mạnh" }
        };
        db.MatHangs.AddRange(resources);
        db.SaveChanges();

        var phuongtiens = new[]
        {
            new PhuongTien { Ten = "Ngua", GiaDiem = 500, MoTa = "Ngựa di chuyển" },
            new PhuongTien { Ten = "Thuyen", GiaDiem = 700, MoTa = "Thuyền biển" },
            new PhuongTien { Ten = "Minecart", GiaDiem = 300, MoTa = "Tàu trên ray" },
            new PhuongTien { Ten = "XeBo", GiaDiem = 400, MoTa = "Xe bộ hành" },
            new PhuongTien { Ten = "MayBay", GiaDiem = 2000, MoTa = "Phương tiện bay" }
        };
        db.PhuongTiens.AddRange(phuongtiens);
        db.SaveChanges();

        var gd = new[]
        {
            new GiaoDich { NguoiChoiId = player1Id, MatHangId = 1, ThoiGian = new DateTime(2025,1,5), GiaThanhToan = 150 },
            new GiaoDich { NguoiChoiId = player1Id, MatHangId = 4, ThoiGian = new DateTime(2025,2,10), GiaThanhToan = 300 },
            new GiaoDich { NguoiChoiId = player4Id, PhuongTienId = 1, ThoiGian = new DateTime(2025,3,12), GiaThanhToan = 500 },
            new GiaoDich { NguoiChoiId = player2Id, MatHangId = 2, ThoiGian = new DateTime(2025,4,1), GiaThanhToan = 450 },
            new GiaoDich { NguoiChoiId = player5Id, PhuongTienId = 3, ThoiGian = new DateTime(2025,5,6), GiaThanhToan = 300 }
        };
        db.GiaoDiches.AddRange(gd);
        db.SaveChanges();
    }
}