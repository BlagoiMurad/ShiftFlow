using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ShiftFlow.Data;

/// <summary>
/// Фабрика, която създава контекста по време на разработка (design time).
/// Използва се от командите на Entity Framework (напр. dotnet ef migrations add),
/// така че миграциите да могат да се създават само от проекта с данните,
/// без да се стартира уеб приложението.
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public const string DefaultConnectionString = "Data Source=shiftflow.db";

    public ApplicationDbContext CreateDbContext(string[] args)
    {
        // Позволява друга база: dotnet ef ... -- "Data Source=друга.db"
        var connectionString = args.Length > 0 ? args[0] : DefaultConnectionString;

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connectionString)
            .Options;

        return new ApplicationDbContext(options);
    }
}
