using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using onigiri.Data;
using onigiri.Endpoints;
using onigiri.Models;


var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JsonOptions>(opt => {
    opt.SerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddAuthorization();

//builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite("Data Source=onigiri.db"));
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentityApiEndpoints<AppUser>()
    .AddRoles<AppRole>()
    .AddEntityFrameworkStores<AppDbContext>();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    using var scope = app.Services.CreateScope();
    await DataSeeder.SeedIngredientAsync(scope.ServiceProvider);
}
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();


app.MapGroup("/api/auth").MapIdentityApi<AppUser>();
app.MapPost("/api/auth/register-member", async (RegisterReq req, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager) =>
{
    var user = new AppUser
    {
        UserName = req.Email,
        Email = req.Email
    };

    var result = await userManager.CreateAsync(user, req.Password);
    if (!result.Succeeded)
    {
        return Results.BadRequest(result.Errors.Select(e => e.Description));
    }

    if (!await roleManager.RoleExistsAsync(AppRole.MEMBER))
    {
        await roleManager.CreateAsync(new AppRole { Name = AppRole.MEMBER });
    }

    await userManager.AddToRoleAsync(user, AppRole.MEMBER);

    return Results.Ok(new { message = $"Đăng ký thành công! Đã phát thẻ {AppRole.MEMBER} cho {req.Email}" });
});
app.MapIngredientEndpoints();
app.MapFoodItemEndpoints();
app.MapInventoryEndpoints();

app.Run();

public record RegisterReq(string Email, string Password);
