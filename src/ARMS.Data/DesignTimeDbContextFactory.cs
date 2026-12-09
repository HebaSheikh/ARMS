using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ARMS.Data;

/// <summary>
/// Used only by <c>dotnet ef</c> so the SQL Server migration set can be built without starting
/// the API. The connection string here picks the provider; no database is contacted to scaffold.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ArmsDbContext>
{
    public ArmsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ArmsDbContext>()
            .UseSqlServer("Server=localhost;Database=ARMS;User Id=sa;Password=Your_password123;TrustServerCertificate=True")
            .Options;
        return new ArmsDbContext(options);
    }
}
