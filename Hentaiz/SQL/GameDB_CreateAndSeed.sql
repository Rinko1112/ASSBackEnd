-- SQL script to create tables and seed data (if you prefer running SQL directly).
-- You can instead use the application's seeder (Database.EnsureCreated + DbSeeder).

CREATE DATABASE GameDB;
GO
USE GameDB;
GO

CREATE TABLE CheDoChoi (
    CheDoId INT IDENTITY PRIMARY KEY,
    TenCheDo NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(500) NULL
);

CREATE TABLE NguoiChoi (
    NguoiChoiId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    MaNguoiChoi NVARCHAR(50) NOT NULL UNIQUE,
    Ten NVARCHAR(100) NOT NULL,
    Email NVARCHAR(200) NOT NULL UNIQUE,
    MatKhauHash NVARCHAR(200) NOT NULL,
    DiemKinhNghiem INT NOT NULL DEFAULT 0,
    CheDoId INT NOT NULL FOREIGN KEY REFERENCES CheDoChoi(CheDoId)
);

CREATE TABLE MatHang (
    MatHangId INT IDENTITY PRIMARY KEY,
    Ten NVARCHAR(200) NOT NULL,
    Loai NVARCHAR(50) NOT NULL,
    GiaDiem INT NOT NULL,
    HinhAnhUrl NVARCHAR(500) NULL,
    MoTa NVARCHAR(500) NULL
);

CREATE TABLE PhuongTien (
    PhuongTienId INT IDENTITY PRIMARY KEY,
    Ten NVARCHAR(200) NOT NULL,
    GiaDiem INT NOT NULL,
    MoTa NVARCHAR(300) NULL
);

CREATE TABLE GiaoDich (
    GiaoDichId BIGINT IDENTITY PRIMARY KEY,
    NguoiChoiId UNIQUEIDENTIFIER NOT NULL FOREIGN KEY REFERENCES NguoiChoi(NguoiChoiId),
    MatHangId INT NULL FOREIGN KEY REFERENCES MatHang(MatHangId),
    PhuongTienId INT NULL FOREIGN KEY REFERENCES PhuongTien(PhuongTienId),
    ThoiGian DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    GiaThanhToan INT NOT NULL,
    CHECK ((MatHangId IS NOT NULL AND PhuongTienId IS NULL) OR (MatHangId IS NULL AND PhuongTienId IS NOT NULL))
);

-- Inserts omitted for brevity; use the app's seeder if possible.
