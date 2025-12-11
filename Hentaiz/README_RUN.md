# GameAPI - ASP.NET Core Web API (Demo for Y2 & Y3)

## Mục tiêu
Project này là một ví dụ hoàn chỉnh để nộp bài Y2 (CSDL) và Y3 (API). Bao gồm:
- Thiết kế database theo ERD (CheDoChoi, NguoiChoi, MatHang, PhuongTien, GiaoDich).
- API endpoints mô tả trong Y3.
- Swagger UI để test.

## Yêu cầu trước khi chạy
- .NET SDK 8.0 (hoặc .NET 7 tương đương — project hiện dùng net8.0)
- SQL Server (có thể dùng LocalDB trên Windows)

## Cách chạy (Windows)
1. Mở PowerShell (hoặc cmd) trong thư mục `GameAPI_Project`.
2. Mở file `appsettings.json` và chỉnh connection string `"GameDB"` nếu cần.
   Mặc định: `Server=(localdb)\\mssqllocaldb;Database=GameDB;Trusted_Connection=True;TrustServerCertificate=True`
3. Chạy:
   dotnet restore
   dotnet build
   dotnet run

4. Mở trình duyệt vào `https://localhost:7220/swagger` (port có thể khác) để xem Swagger UI.

## Lưu ý
- Project sử dụng `Database.EnsureCreated()` và một class `DbSeeder` để tạo dữ liệu mẫu (>=5 bản ghi mỗi bảng).
- Nếu bạn muốn chạy SQL trực tiếp, trong thư mục `SQL/` có file `GameDB_CreateAndSeed.sql`.

## Nội dung chính
- Controllers: MatHangController, NguoiChoiController, GiaoDichController
- Data/GameDbContext.cs
- Models/*.cs