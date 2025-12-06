
public interface ICategoryRepository
{
    Task<Category> GetByIdAsync(int id);
    Task<Category> AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<IEnumerable<Category>> GetAllAsync();  // جهت امنیت بیشتر با لیست عوض کردیم ک تغییر ناخواسته رخ نده
    
}

