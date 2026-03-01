using System;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using onigiri.Data;
using onigiri.Models;

namespace onigiri.Endpoints;

public static class FoodItemEndpoints
{
    public static void MapFoodItemEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/food").RequireAuthorization();

        group.MapGet("/", async (ClaimsPrincipal user, AppDbContext db) =>
        {
            var userId = GetUserId(user);
            
            var fridgeItems = await db.UserFoodItems
                .Include(f => f.Ingredient)
                .Where(f => f.UserId == userId)
                .OrderBy(f => f.ComputedExpiry)
                .Select(f => new 
                {
                    f.Id,
                    IngredientId = f.IngredientId,
                    IngredientName = f.Ingredient!.Name,
                    f.Quantity,
                    f.PurchaseDate,
                    f.Location,
                    f.CustomNote,
                    f.ComputedExpiry
                })
                .ToListAsync();

            return Results.Ok(fridgeItems);
        });

        group.MapPost("/", async (AddFoodItemRequest req, ClaimsPrincipal user, AppDbContext db) =>
        {
            var userId = GetUserId(user);

            var ingredient = await db.Ingredients.FindAsync(req.IngredientId);
            if (ingredient is null) return Results.BadRequest("Nguyên liệu không tồn tại");

            var location = req.Location ?? "Cool";
            var purchaseDate = DateTime.UtcNow;
            int daysToAdd = req.OverrideExpiryDays ?? 
                            (location == "Frozen" ? ingredient.DefaultExpiryFrozen : ingredient.DefaultExpiryCool);

            var newItem = new UserFoodItem
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                IngredientId = req.IngredientId,
                Quantity = req.Quantity,
                PurchaseDate = purchaseDate,
                Location = location,
                OverrideExpiryDays = req.OverrideExpiryDays,
                CustomNote = req.CustomNote,
                ComputedExpiry = purchaseDate.AddDays(daysToAdd)
            };

            db.UserFoodItems.Add(newItem);
            await db.SaveChangesAsync();

            return Results.Ok(new { message = "Đã thêm!", itemId = newItem.Id });
        });

        group.MapPut("/{id}", async (Guid id, UpdateFridgeItemRequest req, ClaimsPrincipal user, AppDbContext db) =>
        {
            var userId = GetUserId(user);
            
            var item = await db.UserFoodItems.Include(f => f.Ingredient)
                                             .FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId);
            if (item is null) return Results.NotFound("Không tìm thấy món trong tủ");

            if (req.Quantity <= 0)
            {
                db.UserFoodItems.Remove(item);
                await db.SaveChangesAsync();
                return Results.Ok(new { message = "Đã loại bỏ" });
            }

            item.Quantity = req.Quantity;
            if (req.CustomNote != null) item.CustomNote = req.CustomNote;

            if (req.Location != null && req.Location != item.Location)
            {
                item.Location = req.Location;
                int daysToAdd = item.OverrideExpiryDays ?? 
                                (item.Location == "Frozen" ? item.Ingredient!.DefaultExpiryFrozen : item.Ingredient!.DefaultExpiryCool);
                
                item.ComputedExpiry = item.PurchaseDate.AddDays(daysToAdd); 
            }

            await db.SaveChangesAsync();
            return Results.Ok(new { message = "Đã cập nhật tình trạng đồ ăn!" });
        });
    }

    private static Guid GetUserId(ClaimsPrincipal user)
    {
        var idString = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(idString, out var userId) ? userId : Guid.Empty;
    }
}


public record AddFoodItemRequest(
    Guid IngredientId, 
    double Quantity, 
    string? Location, 
    int? OverrideExpiryDays, 
    string? CustomNote
);

public record UpdateFridgeItemRequest(
    double Quantity, 
    string? Location, 
    string? CustomNote
);