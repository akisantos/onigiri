using Microsoft.AspNetCore.Identity;

namespace onigiri.Models;

public class AppUser : IdentityUser<Guid>
{
    public ICollection<UserFoodItem> Inventory { get; set; } = new List<UserFoodItem>();
    public ICollection<UserRecipeFavorite> FavoriteRecipes { get; set; } = new List<UserRecipeFavorite>();
    public ICollection<UserAlert> Alerts { get; set; } = new List<UserAlert>();
}
