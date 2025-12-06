
using Microsoft.EntityFrameworkCore;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;
    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Product> AddAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task DeleteAsync(int id)
    {
        var product = await GetByIdAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Products.AnyAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products
                 .Include(p => p.Category)
                 .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId)
    {
        return await _context.Products
                        .Where(p => p.CategoryId == categoryId)
                        .Include(p => p.Category)
                        .ToListAsync();
    }

    public async Task<Product> GetByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task<Product> GetByIdWithCategoryAsync(int id)
    {
        return await _context.Products
              .Include(p => p.Category)
              .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Product>> GetFeaturedAsync(int count)
    {
        return await _context.Products
                 .Where(p => p.Stock > 0)
                 .OrderByDescending(p => p.Price) 
                 .Take(count)
                 .Include(p => p.Category)
                 .ToListAsync();
    }

    public async Task IncreaseStockAsync(int productId, int quantity)
    {
        var product = await GetByIdAsync(productId);
        if (product != null)
        {
            product.Stock += quantity;
            await UpdateAsync(product);
        }
    }

    public async Task ReduceStockAsync(int productId, int quantity)
    {
        var product = await GetByIdAsync(productId);
        if (product != null && product.Stock >= quantity)
        {
            product.Stock -= quantity;
            await UpdateAsync(product);
        }
        else
        {
            throw new InvalidOperationException("موجودی کافی نیست");
        }
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }
}
