using CrudDatabase.Domain;
using Microsoft.EntityFrameworkCore;

namespace CrudDatabase.EntityFramework;

/// <summary>
/// Контекст Entity Framework для работы с базой данных товаров.
/// </summary>
public sealed class CrudDbContext : DbContext
{
    /// <summary>
    /// Создаёт контекст.
    /// </summary>
    /// <param name="options">Параметры подключения и поведения EF Core.</param>
    public CrudDbContext(DbContextOptions<CrudDbContext> options)
        : base(options)
    {
    }

    /// <summary>Набор товаров.</summary>
    public DbSet<Product> Products => Set<Product>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products", "dbo");
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Id).ValueGeneratedOnAdd();
            entity.Property(product => product.Name).HasMaxLength(Product.NameMaxLength).IsRequired();
            entity.Property(product => product.Price).HasPrecision(18, 2);
            entity.Property(product => product.StockQuantity).IsRequired();
        });
    }
}
