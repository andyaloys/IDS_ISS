using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entities.Migrations
{
    public partial class InitialDB : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cds",
                columns: table => new
                {
                    CgNo = table.Column<int>(type: "int", nullable: false),
                    CdCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SysName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cds", x => new { x.CgNo, x.CdCode });
                });

            migrationBuilder.CreateTable(
                name: "NilaiRisiko",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RisikoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Mtu = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Nilai = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TipeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NilaiRisiko", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Risiko",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaksonomiId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    HorizonId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Nama = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Tujuan = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Kejadian = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DampakDeskripsi = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OutstandingDeskripsi = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Sumber = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Pemilik = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Kemungkinan0 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Kemungkinan1 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ExistingControl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Efektifitas = table.Column<int>(type: "int", nullable: true),
                    MitigasiDeskripsi = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Target = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Progres = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Risiko", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UraianRisiko",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RisikoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Uraian = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    TipeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UraianRisiko", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cds");

            migrationBuilder.DropTable(
                name: "NilaiRisiko");

            migrationBuilder.DropTable(
                name: "Risiko");

            migrationBuilder.DropTable(
                name: "UraianRisiko");
        }
    }
}
