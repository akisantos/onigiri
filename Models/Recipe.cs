using System.ComponentModel.DataAnnotations;

namespace onigiri.Models;

public class Recipe
{
    public Guid Id { get; set; }
    
    [Required, MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    public string? ImageUrl { get; set; }
    
    public string Instructions { get; set; } = string.Empty; // text
    public int CookTimeMinutes { get; set; }
    public int Servings { get; set; }
    
    [MaxLength(50)]
    public string Difficulty { get; set; } = "Easy";

    public ICollection<RecipeIngredient> Ingredients { get; set; } = new List<RecipeIngredient>();
}
