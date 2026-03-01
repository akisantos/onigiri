using System.ComponentModel.DataAnnotations;

namespace onigiri.Models;

public class Category
{
    public Guid Id { get; set; }
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }

    public ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
}
