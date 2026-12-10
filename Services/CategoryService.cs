using ShopApi.Database;
using ShopApi.Dtos;
using ShopApi.Interfaces;
using ShopApi.Models;

namespace ShopApi.Services;

public class CategoryService : ICategoryService
{
    private readonly ShopDbContext _db;

    public CategoryService(ShopDbContext db)
    {
        _db = db;
    }

    public CategoryDto AddCategory(CategoryDto category)
    {
        // ბიზნეს წესი: ერთი და იგივე სახელით ორი კატეგორია არ უნდა იყოს
        if (_db.Categories.Any(c => c.Name == category.Name))
        {
            throw new InvalidOperationException($"A category with the name '{category.Name}' already exists.");
        }

        var model = new CategoryModel
        {
            Name = category.Name,
            Description = category.Description
        };

        _db.Categories.Add(model);
        _db.SaveChanges(); // აქ ბაზა ანიჭებს Id-ს

        return ToDto(model);
    }

    public List<CategoryDto> GetAllCategories()
    {
        return _db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto { Id = c.Id, Name = c.Name, Description = c.Description })
            .ToList();
    }

    public CategoryDto? GetCategoryById(int id)
    {
        var model = _db.Categories.Find(id);
        return model == null ? null : ToDto(model);
    }

    public bool UpdateCategory(int id, CategoryDto category)
    {
        var existing = _db.Categories.Find(id);
        if (existing == null)
        {
            return false;
        }

        if (_db.Categories.Any(c => c.Name == category.Name && c.Id != id))
        {
            throw new InvalidOperationException($"A category with the name '{category.Name}' already exists.");
        }

        existing.Name = category.Name;
        existing.Description = category.Description;
        _db.SaveChanges();
        return true;
    }

    public bool DeleteCategory(int id)
    {
        var existing = _db.Categories.Find(id);
        if (existing == null)
        {
            return false;
        }

        _db.Categories.Remove(existing);
        _db.SaveChanges();
        return true;
    }

    private static CategoryDto ToDto(CategoryModel model) => new()
    {
        Id = model.Id,
        Name = model.Name,
        Description = model.Description
    };
}
