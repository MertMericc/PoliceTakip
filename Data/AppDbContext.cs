using Microsoft.EntityFrameworkCore;
using PoliceTakip.Models;

namespace PoliceTakip.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Police> Policeler => Set<Police>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Police>()
            .HasIndex(p => p.PoliceNo)
            .IsUnique();

        // SQLite decimal türünü desteklemediği için double olarak saklanıyor
        modelBuilder.Entity<Police>()
            .Property(p => p.Prim)
            .HasConversion<double>();
    }
}
