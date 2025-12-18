using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Service.CategoryAgg.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly ILogger<CategoryService> _logger;
        public CategoryService(ICategoryRepository categoryRepository,
            IProductRepository productRepository,
            ILogger<CategoryService> logger)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
            _logger = logger;
            
        }
        public async Task<bool> CanDeleteCategoryAsync(int categoryId)  
        {
            _logger.LogDebug(" تلاش برای حذف کتگوری{CategoryId}", categoryId);
            var products = await _productRepository.GetByCategoryAsync(categoryId);
            bool hasProducts = products.Any();
            if (hasProducts)
            {
                _logger.LogWarning(" دسته‌بندی {CategoryId} دارای {Count} محصول است و قابل حذف نیست",
                    categoryId, products.Count());
            }

            return !hasProducts;
        }
   

        public async Task<OperationResult> CreateCategoryAsync(CreateCategoryDto dto)
        {
            _logger.LogInformation(" ایجاد دسته‌بندی جدید: '{Name}'", dto.Name);
            try
            {
                // اعتبارسنجی نام
                bool isValidName = await ValidateCategoryNameAsync(dto.Name);
                if (!isValidName)
                {
                    return OperationResult.FailureResult("نام دسته‌بندی نامعتبر یا تکراری است");
                }

                // ایجاد دسته‌بندی
                var category = new Category
                {
                    Name = dto.Name.Trim(),
                    Description = dto.Description?.Trim(),
                    ImageUrl = dto.ImageUrl
                };

                var createdCategory = await _categoryRepository.AddAsync(category);

                _logger.LogInformation(" دسته‌بندی '{Name}' با شناسه {Id} ایجاد شد",
                    createdCategory.Name, createdCategory.Id);

                return OperationResult.SuccessResult("دسته‌بندی با موفقیت ایجاد شد");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " خطا در ایجاد دسته‌بندی");
                return OperationResult.FailureResult("خطا در ایجاد دسته‌بندی");
            }
        }
        

        public async Task<OperationResult> DeleteCategoryAsync(int categoryId)
        {
            _logger.LogInformation(" درخواست حذف دسته‌بندی {CategoryId}", categoryId);
            try
            {
                // بررسی امکان حذف
                bool canDelete = await CanDeleteCategoryAsync(categoryId);
                if (!canDelete)
                {
                    return OperationResult.FailureResult("دسته‌بندی دارای محصول است و قابل حذف نیست");
                }

                var category = await _categoryRepository.GetByIdAsync(categoryId);
                if (category == null)
                {
                    _logger.LogWarning(" دسته‌بندی {CategoryId} یافت نشد", categoryId);
                    return OperationResult.FailureResult("دسته‌بندی یافت نشد");
                }

                await _categoryRepository.DeleteAsync(categoryId);

                _logger.LogInformation(" دسته‌بندی '{Name}' حذف شد", category.Name);
                return OperationResult.SuccessResult("دسته‌بندی با موفقیت حذف شد");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " خطا در حذف دسته‌بندی");
                return OperationResult.FailureResult("خطا در حذف دسته‌بندی");
            }
        }
        

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesWithProductCountAsync()
        {
            _logger.LogDebug(" دریافت تمام دسته‌بندی‌ها با تعداد محصولات");
            var categories = await _categoryRepository.GetAllAsync();
            var result = new List<CategoryDto>();
            foreach (var category in categories)
            {
                var products = await _productRepository.GetByCategoryAsync(category.Id);

                result.Add(new CategoryDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    Description = category.Description,
                    ImageUrl = category.ImageUrl,
                    ProductCount = products.Count()
                });
            }
            _logger.LogDebug(" {Count} دسته‌بندی دریافت شد", result.Count);
            return result;
        }

        public async Task<IEnumerable<CategoryWithProductsDto>> GetCategoriesWithFeaturedProductsAsync(int productCount)
        {
            _logger.LogDebug(" دریافت دسته‌بندی‌ها با محصولات ویژه (هر کدام {Count} محصول)", productCount);
            var categories = await _categoryRepository.GetAllAsync();
            var result = new List<CategoryWithProductsDto>();
            foreach (var category in categories)
            {
                var products = (await _productRepository.GetByCategoryAsync(category.Id))
                    .Where(P => P.Stock > 0)
                    .OrderByDescending(p => p.Price)
                    .Take(productCount)
                    .Select(p => new ProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price,
                        MainImageUrl = p.MainImageUrl,
                        IsInStock = p.Stock > 0
                    })
                    .ToList();
                if (products.Any())
                {
                    result.Add(new CategoryWithProductsDto
                    {
                        Id = category.Id,
                        Name = category.Name,
                        Description = category.Description,
                        ImageUrl = category.ImageUrl,
                        ProductCount = products.Count,
                        Products = products
                    });
                }
            }
            _logger.LogDebug(" {Count} دسته‌بندی با محصولات ویژه دریافت شد", result.Count);
            return result;
        }

        public async Task<CategoryDto> GetCategoryWithProductsAsync(int categoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category == null)
            {
                _logger.LogWarning(" دسته‌بندی  {categoryId}یافت نشد", categoryId);
                return null;
            }
            var products = await _productRepository.GetByCategoryAsync(categoryId);

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                ImageUrl = category.ImageUrl,
                ProductCount = products.Count()
            };
        }

        public async  Task<OperationResult> UpdateCategoryAsync(int categoryId, UpdateCategoryDto dto)
        {
            _logger.LogInformation(" به‌روزرسانی دسته‌بندی {CategoryId}", categoryId);
            try
            {
                var category = await _categoryRepository.GetByIdAsync(categoryId);

                if (category == null)
                {
                    _logger.LogWarning("⚠️ دسته‌بندی {CategoryId} یافت نشد", categoryId);
                    return OperationResult.FailureResult("دسته‌بندی یافت نشد");
                }

                // اعتبارسنجی نام (اگر تغییر کرده)
                if (!category.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase))
                {
                    bool isValidName = await ValidateCategoryNameAsync(dto.Name);
                    if (!isValidName)
                        return OperationResult.FailureResult("نام جدید نامعتبر یا تکراری است");
                }

                // به‌روزرسانی
                category.Name = dto.Name.Trim();
                category.Description = dto.Description?.Trim();
                category.ImageUrl = dto.ImageUrl;

                await _categoryRepository.UpdateAsync(category);

                _logger.LogInformation(" دسته‌بندی {CategoryId} به‌روزرسانی شد", categoryId);
                return OperationResult.SuccessResult("دسته‌بندی با موفقیت به‌روزرسانی شد");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " خطا در به‌روزرسانی دسته‌بندی");
                return OperationResult.FailureResult("خطا در به‌روزرسانی دسته‌بندی");
            }
        }

        public async Task<bool> ValidateCategoryNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            if (name.Length > 100)
                return false;

            var categories = await _categoryRepository.GetAllAsync();
            bool isDuplicate = categories.Any(c =>
                c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (isDuplicate)
            {
                _logger.LogWarning(" نام دسته‌بندی '{Name}' تکراری است", name);
            }

            return !isDuplicate;
        }
    }
    }

