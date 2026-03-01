using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using onigiri.Models;

namespace onigiri.Data;

public class AppDbContext : IdentityDbContext<AppUser, AppRole, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=onigiri.db");
        }
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<UserFoodItem> UserFoodItems { get; set; }
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
    public DbSet<UserRecipeFavorite> UserRecipeFavorites { get; set; }
    public DbSet<UserAlert> UserAlerts { get; set; }

    public DbSet<UserInventoryItem> UserInventoryItems {get;set;}

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<IdentityUser>().ToTable("Users");
        builder.Entity<IdentityRole>().ToTable("Roles");


        builder.Entity<Ingredient>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();

            
        });

        builder.Entity<UserFoodItem>(entity =>
        {
            
            entity.HasIndex(e => new { e.UserId, e.IngredientId });

            
        });

        builder.Entity<RecipeIngredient>(entity =>
        {
            
            entity.HasIndex(e => new { e.RecipeId, e.IngredientId }).IsUnique();
        });

        builder.Entity<UserRecipeFavorite>(entity =>
        {

            entity.HasIndex(e => new { e.UserId, e.RecipeId }).IsUnique();
        });

    }
}

public class AppRole : IdentityRole<Guid> { 
    public static string ADMIN = "admin";
    public static string MEMBER = "member";
    public static string PAID_MEMBER = "paid_member";
}