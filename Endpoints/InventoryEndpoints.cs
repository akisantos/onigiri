using System;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using onigiri.Data;
using onigiri.Models;

namespace onigiri.Endpoints;

public static class InventoryEndpoints
{
    public static void MapInventoryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/inventory").RequireAuthorization();

        group.MapGet("/", async (ClaimsPrincipal user, AppDbContext db) =>
        {
            var userId = GetUserId(user);

            var inventoryItems = await db.UserInventoryItems
                                    .Where(o => o.UserId == userId)
                                    .ToListAsync();
            return Results.Ok(inventoryItems);
        });

        group.MapGet("/remove", async (ClaimsPrincipal user, AppDbContext db) =>
        {
            var userId = GetUserId(user);
            var removedItems = await db.UserInventoryItems
                                        .Where(o => o.UserId == userId && o.IsRemoved)
                                        .ToListAsync();

            return Results.Ok(removedItems);
        });

        group.MapGet("/consume", async (ClaimsPrincipal user, AppDbContext db) =>
        {
            var userId = GetUserId(user);
            var removedItems = await db.UserInventoryItems
                                        .Where(o => o.UserId == userId && o.IsConsumed)
                                        .ToListAsync();

            return Results.Ok(removedItems);
        });

        group.MapPost("/", async (AddInventoryItemRequest request, 
            ClaimsPrincipal user, 
            AppDbContext db) =>
        {
            var userId = GetUserId(user);

            var newItem = new UserInventoryItem
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                UserId = userId,
                Location = request.Location,
                ExpiryDays = request.ExpiryDays,
                AddDate = DateTime.UtcNow,
                ComputedExpiry = DateTime.UtcNow.AddDays(request.ExpiryDays)
            };

            db.UserInventoryItems.Add(newItem);
            await db.SaveChangesAsync();

            return Results.Ok(new {id = newItem.Id});
        });


        group.MapPut("/{id}", async (Guid Id,UpdateInventoryItemRequest req, ClaimsPrincipal user,AppDbContext db) =>
        {
            var userId = GetUserId(user);

            var existingItem = await db.UserInventoryItems
                                    .FirstOrDefaultAsync(o => o.Id == Id && o.UserId == userId);
            if (existingItem is null)
                return Results.NotFound();

            if (req.Name != null)
                existingItem.Name = req.Name;

            if (req.CustomNote != null)
                existingItem.CustomNote = req.CustomNote;

            if (req.Location != null && req.Location != existingItem.Location)
            {
                existingItem.Location = req.Location;
            }
            
            if (req.ComputedExpiry >= DateTime.UtcNow)
            {
                existingItem.ComputedExpiry = req.ComputedExpiry;
            }
            
            if (req.ExpiryDays > 0)
            {
                existingItem.ExpiryDays = req.ExpiryDays;
            }

            await db.SaveChangesAsync();

            return Results.NoContent();
            
        });

        group.MapPatch("/remove/{id}", async (Guid Id,
                ClaimsPrincipal user, AppDbContext db) =>
        {
            var userId = GetUserId(user);
            var item = await db.UserInventoryItems.FirstOrDefaultAsync(o => o.Id == Id && o.UserId == userId);
            
            if (item is null)
                return Results.NotFound();

            item.IsRemoved = true;
            await db.SaveChangesAsync();
            return Results.Ok();
        });

        group.MapPatch("/consume/{id}", async (Guid Id,
                ClaimsPrincipal user, AppDbContext db) =>
        {
            var userId = GetUserId(user);
            var item = await db.UserInventoryItems.FirstOrDefaultAsync(o => o.Id == Id && o.UserId == userId);
            
            if (item is null)
                return Results.NotFound();

            item.IsConsumed = true;
            await db.SaveChangesAsync();
            return Results.Ok();
        });

        group.MapDelete("/{id}", async (Guid Id, ClaimsPrincipal user, AppDbContext db) =>
        {
            var userId = GetUserId(user);
            var item = await db.UserInventoryItems.FirstOrDefaultAsync(o => o.UserId == userId && o.Id == Id);

            if (item is null)
                return Results.NotFound();
            
            item.IsDeleted = true;

            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        //Scan receipt by AI
        
 
    }

    private static Guid GetUserId(ClaimsPrincipal user)
    {
        var idString = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(idString, out var userId) ? userId : Guid.Empty;
    }
}

public record AddInventoryItemRequest(string Name, string? Location, int ExpiryDays, string? CustomNote);
public record UpdateInventoryItemRequest(string Name, string? Location, int ExpiryDays,DateTime ComputedExpiry, string? CustomNote);