using System.ComponentModel.DataAnnotations;

namespace ShopApi.Dtos;

public class CategoryDto
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public required string Name { get; set; }

    [MaxLength(250)]
    public string? Description { get; set; }
}
