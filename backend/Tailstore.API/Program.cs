using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Tailstore.API.Data;
using Tailstore.API.Models;
using Tailstore.API.Services;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

// ───────────────────────────────────────────────────────────────
// 1. CẤU HÌNH DATABASE – đọc connection string an toàn
//    Thứ tự ưu tiên:
//      (a) Biến môi trường  TAILSTORE_DB_CONNECTION  (production / Docker)
//      (b) User Secrets     (development – dotnet user-secrets)
//      (c) appsettings.json (fallback, KHÔNG ghi secret vào đây)
// ───────────────────────────────────────────────────────────────
static string ConvertPostgresUriToConnectionString(string uriString)
{
    var uri = new Uri(uriString);
    var userInfo = uri.UserInfo.Split(':', 2);
    var username = Uri.UnescapeDataString(userInfo[0]);
    var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty;
    var dbPort = uri.Port > 0 ? uri.Port : 5432;
    var database = uri.AbsolutePath.TrimStart('/');
    return $"Host={uri.Host};Port={dbPort};Database={database};Username={username};Password={password};SSL Mode=Require;Trust Server Certificate=true";
}

var rawConnection =
    Environment.GetEnvironmentVariable("TAILSTORE_DB_CONNECTION")
    ?? Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Database=tailstore;Username=postgres;Password=postgres";

var connectionString = rawConnection.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
    || rawConnection.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase)
    ? ConvertPostgresUriToConnectionString(rawConnection)
    : rawConnection;

builder.Services.AddDbContext<TailstoreDbContext>(options =>
    options.UseNpgsql(connectionString, npgsql =>
    {
        npgsql.CommandTimeout(30);
        // Retry tự động khi mất kết nối tạm thời (PostgreSQL transient errors)
        npgsql.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorCodesToAdd: null);
    }));

// ───────────────────────────────────────────────────────────────
// 2. CẤU HÌNH JWT AUTHENTICATION & PHÂN QUYỀN
// ───────────────────────────────────────────────────────────────
var jwtKey = Environment.GetEnvironmentVariable("TAILSTORE_JWT_SECRET")
    ?? builder.Configuration["JwtSettings:SecretKey"]
    ?? "TailstoreJewelrySecretKey2026SecureJwtAuthentication_TLEE_JWT_SECRET_KEY!";
var jwtIssuer = builder.Configuration["JwtSettings:Issuer"] ?? "Tailstore.API";
var jwtAudience = builder.Configuration["JwtSettings:Audience"] ?? "Tailstore.Client";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // Thuận tiện cho môi trường development
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdminRole", policy => policy.RequireRole(nameof(UserRole.Admin)));
    options.AddPolicy("RequireCustomerRole", policy => policy.RequireRole(nameof(UserRole.Customer)));
});

// ───────────────────────────────────────────────────────────────
// 3. ĐĂNG KÝ DEPENDENCY INJECTION (SERVICES)
// ───────────────────────────────────────────────────────────────
builder.Services.AddScoped<IAuthService, AuthService>();

// ───────────────────────────────────────────────────────────────
// 4. CORS – cho phép frontend HTML (file:// + localhost) gọi API
// ───────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5500",   // Live Server VS Code
                "http://127.0.0.1:5500",
                "http://localhost:8000",   // python3 -m http.server 8000
                "http://127.0.0.1:8000",
                "http://localhost:3000",
                "http://127.0.0.1:3000",
                "http://localhost:8080",
                "http://127.0.0.1:8080",
                "null"                     // file:// origin
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ───────────────────────────────────────────────────────────────
// 5. CÁC CONTROLLERS & OPENAPI
// ───────────────────────────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddOpenApi();

// ───────────────────────────────────────────────────────────────
// 6. BUILD & MIDDLEWARE PIPELINE
// ───────────────────────────────────────────────────────────────
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<TailstoreDbContext>();
        db.Database.Migrate();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Database migration failed on startup.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("FrontendPolicy");

// Authentication phải đứng TRƯỚC Authorization
app.UseAuthentication();
app.UseAuthorization();

// ───────────────────────────────────────────────────────────────
// PHỤC VỤ FRONTEND STATIC FILES (index.html, register.html, assets...)
// ───────────────────────────────────────────────────────────────
var frontendCandidates = new[]
{
    Path.Combine(builder.Environment.ContentRootPath, "frontend"),
    Path.Combine(builder.Environment.ContentRootPath, "wwwroot"),
    Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", ".."))
};
var frontendPath = frontendCandidates.FirstOrDefault(Directory.Exists)
    ?? builder.Environment.ContentRootPath;
if (Directory.Exists(frontendPath))
{
    var fileProvider = new PhysicalFileProvider(frontendPath);
    var contentTypeProvider = new FileExtensionContentTypeProvider();
    contentTypeProvider.Mappings[".svg"] = "image/svg+xml";
    contentTypeProvider.Mappings[".webp"] = "image/webp";

    app.UseDefaultFiles(new DefaultFilesOptions
    {
        FileProvider = fileProvider,
        DefaultFileNames = new List<string> { "index.html" }
    });

    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = fileProvider,
        RequestPath = "",
        ContentTypeProvider = contentTypeProvider
    });
}

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.MapControllers();

// ───────────────────────────────────────────────────────────────
// 7. HEALTH CHECK ENDPOINT – GET /health
//    Trả về JSON: { status, timestamp, environment }
// ───────────────────────────────────────────────────────────────
app.MapGet("/health", (IWebHostEnvironment env) => Results.Ok(new
{
    status = "healthy",
    timestamp = DateTime.UtcNow,
    environment = env.EnvironmentName,
    version = "1.0.0"
}))
.WithName("HealthCheck")
.WithTags("Infrastructure")
.WithSummary("Kiểm tra trạng thái API");

app.MapGet("/checkout", () => Results.File(Path.Combine(frontendPath, "checkout.html"), "text/html"));
app.MapGet("/cart", () => Results.File(Path.Combine(frontendPath, "cart.html"), "text/html"));

app.Run();
