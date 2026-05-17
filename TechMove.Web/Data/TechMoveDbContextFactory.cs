using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TechMove.Web.Data;

public class TechMoveDbContextFactory : IDesignTimeDbContextFactory<TechMoveDbContext>
{
    public TechMoveDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TechMoveDbContext>();
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=TechMoveDb;User Id=sa;Password=YourStrong@Pass123;TrustServerCertificate=True");

        return new TechMoveDbContext(optionsBuilder.Options);
    }
}
