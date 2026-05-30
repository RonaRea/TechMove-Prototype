using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using TechMove.Web.Data;

#nullable disable

namespace TechMove.Web.Migrations;

[DbContext(typeof(TechMoveDbContext))]
partial class TechMoveDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.8");

        modelBuilder.Entity("TechMove.Web.Models.Client", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
                .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);
            b.Property<string>("ContactDetails").IsRequired().HasMaxLength(250).HasColumnType("nvarchar(250)");
            b.Property<string>("Name").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
            b.Property<string>("Region").IsRequired().HasMaxLength(80).HasColumnType("nvarchar(80)");
            b.HasKey("Id");
            b.ToTable("Clients");
            b.HasData(
                new { Id = 1, ContactDetails = "ops@capefreight.example | +27 21 555 0110", Name = "Cape Freight Partners", Region = "Western Cape" },
                new { Id = 2, ContactDetails = "admin@globalrelocation.example | +1 212 555 0188", Name = "Global Relocation Co.", Region = "International" });
        });

        modelBuilder.Entity("TechMove.Web.Models.Contract", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
                .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);
            b.Property<int>("ClientId").HasColumnType("int");
            b.Property<DateTime>("EndDate").HasColumnType("datetime2");
            b.Property<string>("ServiceLevel").IsRequired().HasMaxLength(80).HasColumnType("nvarchar(80)");
            b.Property<string>("SignedAgreementFileName").HasColumnType("nvarchar(max)");
            b.Property<string>("SignedAgreementPath").HasColumnType("nvarchar(max)");
            b.Property<DateTime>("StartDate").HasColumnType("datetime2");
            b.Property<int>("Status").HasColumnType("int");
            b.HasKey("Id");
            b.HasIndex("ClientId");
            b.ToTable("Contracts");
            b.HasData(
                new { Id = 1, ClientId = 1, EndDate = new DateTime(2026, 12, 31), ServiceLevel = "Premium", StartDate = new DateTime(2026, 1, 1), Status = 1 },
                new { Id = 2, ClientId = 2, EndDate = new DateTime(2025, 12, 31), ServiceLevel = "Standard", StartDate = new DateTime(2025, 1, 1), Status = 2 });
        });

        modelBuilder.Entity("TechMove.Web.Models.ServiceRequest", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
                .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);
            b.Property<int>("ContractId").HasColumnType("int");
            b.Property<decimal>("Cost").HasColumnType("decimal(18,2)");
            b.Property<string>("Description").IsRequired().HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<decimal>("ExchangeRate").HasColumnType("decimal(18,4)");
            b.Property<int>("Status").HasColumnType("int");
            b.Property<decimal>("UsdCost").HasColumnType("decimal(18,2)");
            b.HasKey("Id");
            b.HasIndex("ContractId");
            b.ToTable("ServiceRequests");
        });

        modelBuilder.Entity("TechMove.Web.Models.Contract", b =>
        {
            b.HasOne("TechMove.Web.Models.Client", "Client")
                .WithMany("Contracts")
                .HasForeignKey("ClientId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            b.Navigation("Client");
        });

        modelBuilder.Entity("TechMove.Web.Models.ServiceRequest", b =>
        {
            b.HasOne("TechMove.Web.Models.Contract", "Contract")
                .WithMany("ServiceRequests")
                .HasForeignKey("ContractId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            b.Navigation("Contract");
        });
    }
}
