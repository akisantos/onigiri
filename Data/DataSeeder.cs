using System;
using Microsoft.EntityFrameworkCore;
using onigiri.Models;

namespace onigiri.Data;

public static class DataSeeder
{
    public static async Task SeedIngredientAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await db.Database.MigrateAsync();

        if (await db.Ingredients.AnyAsync())
        {
            return;
        }

        var catMeat = new Category { Id = Guid.NewGuid(), Name = "Thịt & Hải Sản", SortOrder = 1 };
        var catVeggie = new Category { Id = Guid.NewGuid(), Name = "Rau Củ Quả", SortOrder = 2 };
        var catStarch = new Category { Id = Guid.NewGuid(), Name = "Tinh Bột & Trứng Sữa", SortOrder = 3 };
        var catSpice = new Category { Id = Guid.NewGuid(), Name = "Gia Vị", SortOrder = 4 };

        db.Categories.AddRange(catMeat, catVeggie, catStarch, catSpice);

        var ingredients = new List<Ingredient>
        {
            // --- THỊT & HẢI SẢN ---
            new() { Id = Guid.NewGuid(), CategoryId = catMeat.Id, Name = "Thịt ba chỉ heo", AlternateNames = new[] {"Thịt lợn", "Pork belly"}, DefaultUnit = "Gram", DefaultExpiryCool = 3, DefaultExpiryFrozen = 30 },
            new() { Id = Guid.NewGuid(), CategoryId = catMeat.Id, Name = "Thịt bò thăn", AlternateNames = new[] {"Thịt bò", "Beef fillet"}, DefaultUnit = "Gram", DefaultExpiryCool = 3, DefaultExpiryFrozen = 30 },
            new() { Id = Guid.NewGuid(), CategoryId = catMeat.Id, Name = "Ức gà", AlternateNames = new[] {"Thịt gà", "Chicken breast"}, DefaultUnit = "Gram", DefaultExpiryCool = 3, DefaultExpiryFrozen = 30 },
            new() { Id = Guid.NewGuid(), CategoryId = catMeat.Id, Name = "Cánh gà", AlternateNames = new[] {"Chicken wings"}, DefaultUnit = "Gram", DefaultExpiryCool = 3, DefaultExpiryFrozen = 30 },
            new() { Id = Guid.NewGuid(), CategoryId = catMeat.Id, Name = "Sườn non heo", AlternateNames = new[] {"Pork ribs"}, DefaultUnit = "Gram", DefaultExpiryCool = 3, DefaultExpiryFrozen = 30 },
            new() { Id = Guid.NewGuid(), CategoryId = catMeat.Id, Name = "Tôm sú", AlternateNames = new[] {"Tiger prawn", "Shrimp"}, DefaultUnit = "Gram", DefaultExpiryCool = 2, DefaultExpiryFrozen = 30 },
            new() { Id = Guid.NewGuid(), CategoryId = catMeat.Id, Name = "Mực ống", AlternateNames = new[] {"Squid"}, DefaultUnit = "Gram", DefaultExpiryCool = 2, DefaultExpiryFrozen = 30 },
            new() { Id = Guid.NewGuid(), CategoryId = catMeat.Id, Name = "Cá hồi phi lê", AlternateNames = new[] {"Salmon"}, DefaultUnit = "Gram", DefaultExpiryCool = 2, DefaultExpiryFrozen = 30 },
            new() { Id = Guid.NewGuid(), CategoryId = catMeat.Id, Name = "Cá lóc", AlternateNames = new[] {"Cá quả", "Snakehead fish"}, DefaultUnit = "Gram", DefaultExpiryCool = 2, DefaultExpiryFrozen = 30 },
            new() { Id = Guid.NewGuid(), CategoryId = catMeat.Id, Name = "Chả lụa", AlternateNames = new[] {"Giò lụa", "Pork roll"}, DefaultUnit = "Gram", DefaultExpiryCool = 7, DefaultExpiryFrozen = 30 },

            // --- RAU CỦ QUẢ (Phần 1) ---
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Cà chua", AlternateNames = new[] {"Tomato"}, DefaultUnit = "Trái", DefaultExpiryCool = 7, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Cà rốt", AlternateNames = new[] {"Carrot"}, DefaultUnit = "Củ", DefaultExpiryCool = 14, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Khoai tây", AlternateNames = new[] {"Potato"}, DefaultUnit = "Củ", DefaultExpiryCool = 30, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Hành tây", AlternateNames = new[] {"Onion"}, DefaultUnit = "Củ", DefaultExpiryCool = 30, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Tỏi", AlternateNames = new[] {"Garlic"}, DefaultUnit = "Củ", DefaultExpiryCool = 60, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Hành tím", AlternateNames = new[] {"Shallot"}, DefaultUnit = "Củ", DefaultExpiryCool = 60, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Gừng", AlternateNames = new[] {"Ginger"}, DefaultUnit = "Củ", DefaultExpiryCool = 30, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Sả", AlternateNames = new[] {"Lemongrass"}, DefaultUnit = "Cây", DefaultExpiryCool = 14, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Rau muống", AlternateNames = new[] {"Water spinach"}, DefaultUnit = "Bó", DefaultExpiryCool = 3, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Cải thìa", AlternateNames = new[] {"Bok choy"}, DefaultUnit = "Bó", DefaultExpiryCool = 5, DefaultExpiryFrozen = 0 },

            // --- RAU CỦ QUẢ (Phần 2) ---
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Bắp cải", AlternateNames = new[] {"Cabbage"}, DefaultUnit = "Bắp", DefaultExpiryCool = 10, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Súp lơ xanh", AlternateNames = new[] {"Bông cải xanh", "Broccoli"}, DefaultUnit = "Bắp", DefaultExpiryCool = 7, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Dưa leo", AlternateNames = new[] {"Dưa chuột", "Cucumber"}, DefaultUnit = "Trái", DefaultExpiryCool = 7, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Ớt chuông", AlternateNames = new[] {"Bell pepper"}, DefaultUnit = "Trái", DefaultExpiryCool = 7, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Bí đỏ", AlternateNames = new[] {"Pumpkin"}, DefaultUnit = "Trái", DefaultExpiryCool = 30, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Nấm kim châm", AlternateNames = new[] {"Enoki mushroom"}, DefaultUnit = "Bịch", DefaultExpiryCool = 5, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Nấm đùi gà", AlternateNames = new[] {"King oyster mushroom"}, DefaultUnit = "Bịch", DefaultExpiryCool = 7, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Măng tây", AlternateNames = new[] {"Asparagus"}, DefaultUnit = "Bó", DefaultExpiryCool = 4, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Ngò rí", AlternateNames = new[] {"Rau mùi", "Coriander"}, DefaultUnit = "Bó", DefaultExpiryCool = 5, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catVeggie.Id, Name = "Hành lá", AlternateNames = new[] {"Scallion"}, DefaultUnit = "Bó", DefaultExpiryCool = 5, DefaultExpiryFrozen = 0 },

            // --- TINH BỘT & TRỨNG SỮA ---
            new() { Id = Guid.NewGuid(), CategoryId = catStarch.Id, Name = "Gạo tẻ", AlternateNames = new[] {"Rice"}, DefaultUnit = "Ký", DefaultExpiryCool = 180, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catStarch.Id, Name = "Bún tươi", AlternateNames = new[] {"Rice vermicelli"}, DefaultUnit = "Ký", DefaultExpiryCool = 2, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catStarch.Id, Name = "Phở khô", AlternateNames = new[] {"Pho noodles"}, DefaultUnit = "Bịch", DefaultExpiryCool = 180, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catStarch.Id, Name = "Bánh mì", AlternateNames = new[] {"Bread"}, DefaultUnit = "Ổ", DefaultExpiryCool = 3, DefaultExpiryFrozen = 30 },
            new() { Id = Guid.NewGuid(), CategoryId = catStarch.Id, Name = "Trứng gà", AlternateNames = new[] {"Chicken egg"}, DefaultUnit = "Quả", DefaultExpiryCool = 21, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catStarch.Id, Name = "Trứng vịt", AlternateNames = new[] {"Duck egg"}, DefaultUnit = "Quả", DefaultExpiryCool = 21, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catStarch.Id, Name = "Sữa tươi không đường", AlternateNames = new[] {"Fresh milk"}, DefaultUnit = "Hộp", DefaultExpiryCool = 7, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catStarch.Id, Name = "Phô mai lát", AlternateNames = new[] {"Cheese slices"}, DefaultUnit = "Bịch", DefaultExpiryCool = 60, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catStarch.Id, Name = "Bơ lạt", AlternateNames = new[] {"Unsalted butter"}, DefaultUnit = "Hộp", DefaultExpiryCool = 60, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catStarch.Id, Name = "Xúc xích Đức", AlternateNames = new[] {"Sausage"}, DefaultUnit = "Bịch", DefaultExpiryCool = 14, DefaultExpiryFrozen = 30 },

            // --- GIA VỊ & LINH TINH ---
            new() { Id = Guid.NewGuid(), CategoryId = catSpice.Id, Name = "Muối tinh", AlternateNames = new[] {"Salt"}, DefaultUnit = "Hũ", DefaultExpiryCool = 365, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catSpice.Id, Name = "Đường cát", AlternateNames = new[] {"Sugar"}, DefaultUnit = "Hũ", DefaultExpiryCool = 365, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catSpice.Id, Name = "Nước mắm", AlternateNames = new[] {"Fish sauce"}, DefaultUnit = "Chai", DefaultExpiryCool = 365, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catSpice.Id, Name = "Nước tương", AlternateNames = new[] {"Xì dầu", "Soy sauce"}, DefaultUnit = "Chai", DefaultExpiryCool = 365, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catSpice.Id, Name = "Dầu ăn", AlternateNames = new[] {"Cooking oil"}, DefaultUnit = "Chai", DefaultExpiryCool = 365, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catSpice.Id, Name = "Tiêu đen", AlternateNames = new[] {"Black pepper"}, DefaultUnit = "Hũ", DefaultExpiryCool = 365, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catSpice.Id, Name = "Bột ngọt", AlternateNames = new[] {"Mì chính", "MSG"}, DefaultUnit = "Bịch", DefaultExpiryCool = 365, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catSpice.Id, Name = "Hạt nêm", AlternateNames = new[] {"Seasoning powder"}, DefaultUnit = "Bịch", DefaultExpiryCool = 365, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catSpice.Id, Name = "Tương ớt", AlternateNames = new[] {"Chili sauce"}, DefaultUnit = "Chai", DefaultExpiryCool = 180, DefaultExpiryFrozen = 0 },
            new() { Id = Guid.NewGuid(), CategoryId = catSpice.Id, Name = "Giấm trắng", AlternateNames = new[] {"White vinegar"}, DefaultUnit = "Chai", DefaultExpiryCool = 365, DefaultExpiryFrozen = 0 }
        };

        db.Ingredients.AddRange(ingredients);
        await db.SaveChangesAsync();
    }
}
