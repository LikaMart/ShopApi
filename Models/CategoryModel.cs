using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopApi.Models;

[Table("Categories")]
public class CategoryModel
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public required string Name { get; set; }

    [MaxLength(250)]
    public string? Description { get; set; }
}
