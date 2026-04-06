using Microsoft.EntityFrameworkCore;
using GestaoTalentos.Domain;

namespace GestaoTalentos.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pais>().HasKey(p => p.Id);
    }


    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Pais> Pais { get; set; } = null!;

    public DbSet<Area> Areas { get; set; } = null!;

    public DbSet<Role> Roles { get; set; } = null!;

    public DbSet<Experiencia> Experiencias { get; set; } = null!;

   
}
