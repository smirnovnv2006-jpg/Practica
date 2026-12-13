using Microsoft.EntityFrameworkCore;

namespace DbCrud;

// "Мост" между C# и базой. Хранит DbSet'ы — коллекции, через которые
// мы читаем и пишем в таблицы.
public sealed class EduStatsDbContext : DbContext
{
    public EduStatsDbContext(DbContextOptions<EduStatsDbContext> options)
        : base(options) { }

    public DbSet<Student> Students { get; set; } = null!;

    // Здесь опишем, как классы соотносятся с таблицами.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>().HasKey(s => s.Id);
        modelBuilder.Entity<Student>()
            .HasIndex(s => s.Email)
            .IsUnique();
    }
}