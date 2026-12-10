using ShopApi.Dtos;

namespace ShopApi.Interfaces;

public interface ICategoryService
{
    CategoryDto AddCategory(CategoryDto category);
    List<CategoryDto> GetAllCategories();
    CategoryDto? GetCategoryById(int id);
    bool UpdateCategory(int id, CategoryDto category);
    bool DeleteCategory(int id);
}
