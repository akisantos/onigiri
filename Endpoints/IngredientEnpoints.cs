using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using onigiri.Data;
using onigiri.Models;

namespace onigiri.Endpoints;

public static class IngredientEnpoints
{
    public static void MapIngredientEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/ingredient")
                        .RequireAuthorization();

        group.MapGet("/", async (ClaimsPrincipal user, AppDbContext db) =>
        {
            var ingredients = await db.Ingredients
                                        .Include(i => i.Category)
                                        .ToListAsync();
            return Results.Ok(ingredients);
        }).RequireAuthorization(p => p.RequireRole(AppRole.MEMBER));
    }
}
