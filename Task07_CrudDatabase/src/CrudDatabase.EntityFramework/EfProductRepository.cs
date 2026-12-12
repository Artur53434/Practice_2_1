using CrudDatabase.Domain;
using Microsoft.EntityFrameworkCore;

namespace CrudDatabase.EntityFramework;

/// <summary>
/// Репозиторий товаров на Entity Framework Core.
/// </summary>
public sealed class EfProductRepository : IProductRepository
{
    private readonly DbContextOptions<CrudDbContext> _options;

    /// <summary>
    /// Создаёт репозиторий.
    /// </summary>
    /// <param name="options">Параметры контекста EF Core.</param>
    public EfProductRepository(DbContextOptions<CrudDbContext> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options;
    }

    /// <summary>
    /// Создаёт репозиторий по строке подключения.
    /// </summary>
    /// <param name="connectionString">Строка подключения к SQL Server.</param>
    /// <returns>Репозиторий Entity Framework.</returns>
    public static EfProductRepository Create(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        var options = new DbContextOptionsBuilder<CrudDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new EfProductRepository(options);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var context = new CrudDbContext(_options);

        return await context.Products
            .AsNoTracking()
            .OrderBy(static product => product.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = new CrudDbContext(_options);

        return await context.Products
            .AsNoTracking()
            .SingleOrDefaultAsync(product => product.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        product.Validate();

        await using var context = new CrudDbContext(_options);
        context.Products.Add(product);
        await context.SaveChangesAsync(cancellationToken);

        return product.Id;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        product.Validate();

        await using var context = new CrudDbContext(_options);
        Product? existing = await context.Products
            .SingleOrDefaultAsync(item => item.Id == product.Id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        existing.Name = product.Name;
        existing.Price = product.Price;
        existing.StockQuantity = product.StockQuantity;

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = new CrudDbContext(_options);
        Product? existing = await context.Products
            .SingleOrDefaultAsync(product => product.Id == id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        context.Products.Remove(existing);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
