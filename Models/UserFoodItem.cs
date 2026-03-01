using System.ComponentModel.DataAnnotations;

namespace onigiri.Models;

public class UserFoodItem
{
    public Guid Id { get; set; }
    
    public Guid UserId { get; set; }
    public AppUser? User { get; set; }
    
    public Guid IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }
    
    public double Quantity { get; set; }
    public DateTime PurchaseDate { get; set; }
    
    [MaxLength(50)]
    public string? Location { get; set; } 
    
    public int? OverrideExpiryDays { get; set; }
    
    [MaxLength(500)]
    public string? CustomNote { get; set; }

    public DateTime ComputedExpiry { get; set; }
}
