using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Splivo.Infrastructure.Modules;
using Splivo.Module.Core;
using Splivo.Module.Core.Controllers.API;
using Splivo.Module.Data;

var builder = WebApplication.CreateBuilder(args);

// ---------- Modules ----------
// Each module registers its own services through its IModuleInitializer.
var moduleAssemblies = new[]
{
    typeof(IModuleInitializer).Assembly,                 // Splivo.Infrastructure
    typeof(SplivoDbContext).Assembly,                    // Splivo.Module.Data
    typeof(Splivo.Module.Service.ModuleInitializer).Assembly,
    typeof(AuthController).Assembly                      // Splivo.Module.Core
};

builder.Services.AddDbContext<SplivoDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsql => npgsql.MigrationsAssembly(typeof(Program).Assembly.GetName().Name)));

builder.Services.AddModules(builder.Configuration, moduleAssemblies);

// ---------- MVC ----------
var mvc = builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
foreach (var assembly in moduleAssemblies)
{
    mvc.AddApplicationPart(assembly);
}

// ---------- CORS (browsers only; native mobile apps are not subject to CORS) ----------
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(allowedOrigins)
    .AllowAnyHeader()
    .AllowAnyMethod()));

// ---------- Rate limiting ----------
var authPermitLimit = builder.Configuration.GetValue("RateLimiting:Auth:PermitLimit", 20);
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy(RateLimitPolicies.Auth, httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = authPermitLimit,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

// ---------- Swagger ----------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Splivo API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste the access token returned by /api/auth/login."
    });
    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var app = builder.Build();

// ---------- Pipeline ----------
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseModules(app.Environment);   // module middleware, e.g. serving uploaded files
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Redirect root URL to Swagger
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();
