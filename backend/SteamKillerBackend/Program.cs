using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

// ==============================
// ОСНОВНОЙ КОД (top-level statements)
// ==============================
var builder = WebApplication.CreateBuilder(args);

// База данных
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=games.db"));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// JWT-авторизация
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "SteamSerbia",
            ValidAudience = "SteamSerbia",
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("твой-супер-длинный-секрет-ключ-минимум-32-символа-1234567890"))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();

// API эндпоинты
app.MapGet("/api/games", async (AppDbContext db) =>
    await db.Games
        .Select(g => new { g.Id, g.Title, g.Price, g.CoverUrl, g.Genre, g.SizeMb })
        .ToListAsync());

app.MapGet("/api/games/{id:int}", async (int id, AppDbContext db) =>
    await db.Games.FindAsync(id) is Game game ? Results.Ok(game) : Results.NotFound());

app.Run();


// ==============================
// КЛАССЫ (ДОЛЖНЫ БЫТЬ ПОСЛЕ app.Run() в .NET 9)
// ==============================
public abstract class Product
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string CoverUrl { get; set; } = string.Empty;
}

public class Game : Product
{
    public string Genre { get; set; } = string.Empty;
    public long SizeMb { get; set; }
    public string DownloadUrl { get; set; } = string.Empty;
}

public class AppDbContext : DbContext
{
    public DbSet<Game> Games => Set<Game>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>().HasData(
            new Game { Id = 1, Title = "Cyber Ninja 2077", Price = 0m, CoverUrl = "/covers/cyber.jpg", Genre = "Action", SizeMb = 8500 },
            new Game { Id = 2, Title = "Neon Racing X", Price = 9.99m, CoverUrl = "/covers/racing.jpg", Genre = "Racing", SizeMb = 4200 },
            new Game { Id = 3, Title = "Void Explorer", Price = 19.99m, CoverUrl = "/covers/rpg.jpg", Genre = "RPG", SizeMb = 12500 }
        );
    }
}