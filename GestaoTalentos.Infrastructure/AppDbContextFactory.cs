using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GestaoTalentos.Infrastructure;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        // Substitua pela sua connection string real
        optionsBuilder.UseNpgsql("Host=localhost;Database=TalentosDB;Username=postgres;Password=cris2004");

        return new AppDbContext(optionsBuilder.Options);
    }
}