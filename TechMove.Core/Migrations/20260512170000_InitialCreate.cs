using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace TechMove.Web.Migrations;

[DbContext(typeof(Data.TechMoveDbContext))]
[Migration("20260512170000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Clients",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                ContactDetails = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                Region = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clients", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Contracts",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                ClientId = table.Column<int>(type: "int", nullable: false),
                StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                ServiceLevel = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                SignedAgreementFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SignedAgreementPath = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Contracts", x => x.Id);
                table.ForeignKey(
                    name: "FK_Contracts_Clients_ClientId",
                    column: x => x.ClientId,
                    principalTable: "Clients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ServiceRequests",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                ContractId = table.Column<int>(type: "int", nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                UsdCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Cost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                ExchangeRate = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceRequests", x => x.Id);
                table.ForeignKey(
                    name: "FK_ServiceRequests_Contracts_ContractId",
                    column: x => x.ContractId,
                    principalTable: "Contracts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.Sql("""
            SET IDENTITY_INSERT [Clients] ON;
            INSERT INTO [Clients] ([Id], [ContactDetails], [Name], [Region])
            VALUES
                (1, N'ops@capefreight.example | +27 21 555 0110', N'Cape Freight Partners', N'Western Cape'),
                (2, N'admin@globalrelocation.example | +1 212 555 0188', N'Global Relocation Co.', N'International');
            SET IDENTITY_INSERT [Clients] OFF;

            SET IDENTITY_INSERT [Contracts] ON;
            INSERT INTO [Contracts] ([Id], [ClientId], [EndDate], [ServiceLevel], [SignedAgreementFileName], [SignedAgreementPath], [StartDate], [Status])
            VALUES
                (1, 1, '2026-12-31T00:00:00.0000000', N'Premium', NULL, NULL, '2026-01-01T00:00:00.0000000', 1),
                (2, 2, '2025-12-31T00:00:00.0000000', N'Standard', NULL, NULL, '2025-01-01T00:00:00.0000000', 2);
            SET IDENTITY_INSERT [Contracts] OFF;
            """);

        migrationBuilder.CreateIndex(
            name: "IX_Contracts_ClientId",
            table: "Contracts",
            column: "ClientId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequests_ContractId",
            table: "ServiceRequests",
            column: "ContractId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ServiceRequests");
        migrationBuilder.DropTable(name: "Contracts");
        migrationBuilder.DropTable(name: "Clients");
    }
}
