using Microsoft.AspNetCore.Mvc;
using ShopApi.Dtos;
using ShopApi.Interfaces;

namespace ShopApi.Controllers;

/// <summary>
/// პროდუქტების კატეგორიები - სრული CRUD.
/// GET    api/categories        - ყველა
/// GET    api/categories/{id}   - ერთი
/// POST   api/categories        - შექმნა
/// PUT    api/categories/{id}   - განახლება
/// DELETE api/categories/{id}   - წაშლა
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    // სერვისი მოდის DI-ით (Program.cs-ში დარეგისტრირებულია AddScoped-ით)
    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public ActionResult<List<CategoryDto>> GetAll()
    {
        // ცარიელი სია შეცდომა არ არის - ვაბრუნებთ 200-ს და []
        return Ok(_categoryService.GetAllCategories());
    }

    [HttpGet("{id}")]
    public ActionResult<CategoryDto> GetById(int id)
    {
        var category = _categoryService.GetCategoryById(id);
        if (category == null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "კატეგორია ვერ მოიძებნა",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Category with id {id} does not exist."
            });
        }

        return Ok(category);
    }

    [HttpPost]
    public ActionResult<CategoryDto> Create(CategoryDto req)
    {
        try
        {
            var created = _categoryService.AddCategory(req);
            // 201 Created + Location: api/categories/{id}
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ProblemDetails
            {
                Title = "ასეთი კატეგორია უკვე არსებობს",
                Status = StatusCodes.Status409Conflict,
                Detail = ex.Message
            });
        }
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, CategoryDto req)
    {
        try
        {
            if (!_categoryService.UpdateCategory(id, req))
            {
                return NotFound(new ProblemDetails
                {
                    Title = "კატეგორია ვერ მოიძებნა",
                    Status = StatusCodes.Status404NotFound
                });
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ProblemDetails
            {
                Title = "ასეთი კატეგორია უკვე არსებობს",
                Status = StatusCodes.Status409Conflict,
                Detail = ex.Message
            });
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (!_categoryService.DeleteCategory(id))
        {
            return NotFound(new ProblemDetails
            {
                Title = "კატეგორია ვერ მოიძებნა",
                Status = StatusCodes.Status404NotFound
            });
        }

        return NoContent();
    }
}
