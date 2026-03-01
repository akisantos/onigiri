namespace onigiri.Models;

public class RecipeIngredient
{
    public Guid Id { get; set; }
    
    public Guid RecipeId { get; set; }
    public Recipe? Recipe { get; set; }
    
    public Guid IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }
    
    public double RequiredQuantity { get; set; }
    public int? StepOrder { get; set; }
}
