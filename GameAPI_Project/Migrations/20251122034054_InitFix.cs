using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CheDoChois",
                columns: table => new
                {
                    CheDoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenCheDo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CheDoChois", x => x.CheDoId);
                });

            migrationBuilder.CreateTable(
                name: "MatHangs",
                columns: table => new
                {
                    MatHangId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ten = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Loai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GiaDiem = table.Column<int>(type: "int", nullable: false),
                    HinhAnhUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatHangs", x => x.MatHangId);
                });

            migrationBuilder.CreateTable(
                name: "PhuongTiens",
                columns: table => new
                {
                    PhuongTienId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ten = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GiaDiem = table.Column<int>(type: "int", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhuongTiens", x => x.PhuongTienId);
                });

            migrationBuilder.CreateTable(
                name: "NguoiChois",
                columns: table => new
                {
                    NguoiChoiId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaNguoiChoi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MatKhauHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiemKinhNghiem = table.Column<int>(type: "int", nullable: false),
                    CheDoId = table.Column<int>(type: "int", nullable: false),
                    CheDoChoiCheDoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiChois", x => x.NguoiChoiId);
                    table.ForeignKey(
                        name: "FK_NguoiChois_CheDoChois_CheDoChoiCheDoId",
                        column: x => x.CheDoChoiCheDoId,
                        principalTable: "CheDoChois",
                        principalColumn: "CheDoId");
                });

            migrationBuilder.CreateTable(
                name: "GiaoDiches",
                columns: table => new
                {
                    GiaoDichId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NguoiChoiId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MatHangId = table.Column<int>(type: "int", nullable: true),
                    PhuongTienId = table.Column<int>(type: "int", nullable: true),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GiaThanhToan = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaoDiches", x => x.GiaoDichId);
                    table.ForeignKey(
                        name: "FK_GiaoDiches_MatHangs_MatHangId",
                        column: x => x.MatHangId,
                        principalTable: "MatHangs",
                        principalColumn: "MatHangId");
                    table.ForeignKey(
                        name: "FK_GiaoDiches_NguoiChois_NguoiChoiId",
                        column: x => x.NguoiChoiId,
                        principalTable: "NguoiChois",
                        principalColumn: "NguoiChoiId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GiaoDiches_PhuongTiens_PhuongTienId",
                        column: x => x.PhuongTienId,
                        principalTable: "PhuongTiens",
                        principalColumn: "PhuongTienId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_GiaoDiches_MatHangId",
                table: "GiaoDiches",
                column: "MatHangId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoDiches_NguoiChoiId",
                table: "GiaoDiches",
                column: "NguoiChoiId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoDiches_PhuongTienId",
                table: "GiaoDiches",
                column: "PhuongTienId");

            migrationBuilder.CreateIndex(
                name: "IX_NguoiChois_CheDoChoiCheDoId",
                table: "NguoiChois",
                column: "CheDoChoiCheDoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GiaoDiches");

            migrationBuilder.DropTable(
                name: "MatHangs");

            migrationBuilder.DropTable(
                name: "NguoiChois");

            migrationBuilder.DropTable(
                name: "PhuongTiens");

            migrationBuilder.DropTable(
                name: "CheDoChois");
        }
    }
}
