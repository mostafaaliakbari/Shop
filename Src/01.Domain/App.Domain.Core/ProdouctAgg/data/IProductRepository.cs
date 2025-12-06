
public interface IProductRepository
{
    Task<Product> GetByIdAsync(int id);
    Task<Product> GetByIdWithCategoryAsync(int id);
    Task<IEnumerable<Product>> GetAllAsync();
    Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId);
    Task<IEnumerable<Product>> GetFeaturedAsync(int count);
    Task<Product> AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task ReduceStockAsync(int productId, int quantity);
    Task IncreaseStockAsync(int productId, int quantity);
}

