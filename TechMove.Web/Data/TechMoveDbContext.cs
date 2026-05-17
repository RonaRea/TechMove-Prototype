using Microsoft.EntityFrameworkCore;
using TechMove.Web.Models;

namespace TechMove.Web.Data;

public class TechMoveDbContext(DbContextOptions<TechMoveDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();

    public DbSet<Contract> Contracts => Set<Contract>();

    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Client>().HasData(
            new Client { Id = 1, Name = "Cape Freight Partners", ContactDetails = "ops@capefreight.example | +27 21 555 0110", Region = "Western Cape" },
            new Client { Id = 2, Name = "Global Relocation Co.", ContactDetails = "admin@globalrelocation.example | +1 212 555 0188", Region = "International" });

        modelBuilder.Entity<Contract>().HasData(
            new Contract
            {
                Id = 1,
                ClientId = 1,
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 12, 31),
                Status = ContractStatus.Active,
                ServiceLevel = "Premium"
            },
            new Contract
            {
                Id = 2,
                ClientId = 2,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 12, 31),
                Status = ContractStatus.Expired,
                ServiceLevel = "Standard"
            });
    }
}
