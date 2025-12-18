public interface ICategoryService
{
    Task<CategoryDto> GetCategoryWithProductsAsync(int categoryId);
    Task<IEnumerable<CategoryDto>> GetAllCategoriesWithProductCountAsync();
    Task<IEnumerable<CategoryWithProductsDto>> GetCategoriesWithFeaturedProductsAsync(int productCount);


    Task<bool> CanDeleteCategoryAsync(int categoryId);
    Task<bool> ValidateCategoryNameAsync(string name);

    Task<OperationResult> CreateCategoryAsync(CreateCategoryDto dto);
    Task<OperationResult> UpdateCategoryAsync(int categoryId, UpdateCategoryDto dto);
    Task<OperationResult> DeleteCategoryAsync(int categoryId);
}