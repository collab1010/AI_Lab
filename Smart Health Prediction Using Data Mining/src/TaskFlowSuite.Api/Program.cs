using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TaskFlowSuite.Api.Data;
using TaskFlowSuite.Api.Services;
using TaskFlowSuite.Shared.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddSingleton<JwtTokenService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, ValidateAudience = true, ValidateLifetime = true, ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"], ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddCors(opt => opt.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Users.Any())
    {
        var demo = new UserEntity { FullName = "Demo Developer", Email = "demo@taskflow.dev", PasswordHash = HashPassword("Demo123!") };
        db.Users.Add(demo);
        db.Tasks.AddRange(
            new TaskEntity { UserId = demo.Id, Title = "Upgrade Razor UI to .NET 11 & C# 15", Category = "Engineering", Priority = TaskPriority.High, DueDate = DateTime.Today.AddDays(1) },
            new TaskEntity { UserId = demo.Id, Title = "Verify MAUI 11 CoreCLR Runtime", Category = "Engineering", Priority = TaskPriority.Critical, IsCompleted = true }
        );
        db.SaveChanges();
    }
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/api/auth/register", async (RegisterRequest req, AppDbContext db, JwtTokenService jwt) =>
{
    var email = req.Email.Trim().ToLowerInvariant();
    if (await db.Users.AnyAsync(u => u.Email == email)) return Results.BadRequest("Email already registered.");
    var user = new UserEntity { FullName = req.FullName.Trim(), Email = email, PasswordHash = HashPassword(req.Password) };
    db.Users.Add(user); await db.SaveChangesAsync();
    return Results.Ok(jwt.GenerateToken(user));
});

app.MapPost("/api/auth/login", async (LoginRequest req, AppDbContext db, JwtTokenService jwt) =>
{
    var email = req.Email.Trim().ToLowerInvariant();
    var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
    if (user is null || user.PasswordHash != HashPassword(req.Password)) return Results.Unauthorized();
    return Results.Ok(jwt.GenerateToken(user));
});

var tasks = app.MapGroup("/api/tasks").RequireAuthorization();
tasks.MapGet("/", async (ClaimsPrincipal p, AppDbContext db, string? search, TaskStatusFilter? filter) =>
{
    var uid = GetUserId(p);
    var q = db.Tasks.Where(t => t.UserId == uid);
    if (filter == TaskStatusFilter.Active) q = q.Where(t => !t.IsCompleted);
    if (filter == TaskStatusFilter.Completed) q = q.Where(t => t.IsCompleted);
    if (!string.IsNullOrWhiteSpace(search)) { var s = search.Trim().ToLower(); q = q.Where(t => t.Title.ToLower().Contains(s)); }
    return Results.Ok(await q.OrderBy(t => t.IsCompleted).ThenByDescending(t => t.Priority)
        .Select(t => new TaskItemDto { Id = t.Id, Title = t.Title, Description = t.Description, Category = t.Category, Priority = t.Priority, IsCompleted = t.IsCompleted, DueDate = t.DueDate, CreatedAtUtc = t.CreatedAtUtc }).ToListAsync());
});
tasks.MapGet("/summary", async (ClaimsPrincipal p, AppDbContext db) =>
{
    var list = await db.Tasks.Where(t => t.UserId == GetUserId(p)).ToListAsync();
    return Results.Ok(new DashboardSummaryDto { TotalTasks = list.Count, CompletedTasks = list.Count(t => t.IsCompleted), PendingTasks = list.Count(t => !t.IsCompleted), HighPriorityPending = list.Count(t => !t.IsCompleted && t.Priority >= TaskPriority.High) });
});
tasks.MapPost("/", async (CreateTaskRequest req, ClaimsPrincipal p, AppDbContext db) =>
{
    var e = new TaskEntity { UserId = GetUserId(p), Title = req.Title.Trim(), Description = req.Description?.Trim(), Category = req.Category, Priority = req.Priority, DueDate = req.DueDate };
    db.Tasks.Add(e); await db.SaveChangesAsync();
    return Results.Ok(new TaskItemDto { Id = e.Id, Title = e.Title, Description = e.Description, Category = e.Category, Priority = e.Priority, IsCompleted = e.IsCompleted, DueDate = e.DueDate, CreatedAtUtc = e.CreatedAtUtc });
});
tasks.MapPatch("/{id:guid}/toggle", async (Guid id, ClaimsPrincipal p, AppDbContext db) =>
{
    var t = await db.Tasks.FirstOrDefaultAsync(x => x.Id == id && x.UserId == GetUserId(p));
    if (t is null) return Results.NotFound();
    t.IsCompleted = !t.IsCompleted; await db.SaveChangesAsync(); return Results.NoContent();
});
tasks.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal p, AppDbContext db) =>
{
    var t = await db.Tasks.FirstOrDefaultAsync(x => x.Id == id && x.UserId == GetUserId(p));
    if (t is null) return Results.NotFound();
    db.Tasks.Remove(t); await db.SaveChangesAsync(); return Results.NoContent();
});

app.Run();
static Guid GetUserId(ClaimsPrincipal u) => Guid.Parse(u.FindFirstValue(ClaimTypes.NameIdentifier) ?? u.FindFirstValue("sub")!);
static string HashPassword(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
