using Microsoft.EntityFrameworkCore;
using Tenanto.Application.Auth.Interfaces;
using Tenanto.Application.Auth.Services;
using Tenanto.Application.Common.Interfaces;
using Tenanto.Infrastructure.Persistence;
using Tenanto.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Database ──
builder.Services.AddDbContext<TenantoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Distributed Cache ──
// TODO [REDIS SETUP]: Replace this with AddStackExchangeRedisCache once Docker Redis is running.
// Install: dotnet add Tenanto.API package Microsoft.Extensions.Caching.StackExchangeRedis
// Then replace the line below with:
//   builder.Services.AddStackExchangeRedisCache(options =>
//   {
//       options.Configuration = builder.Configuration.GetConnectionString("Redis");
//   });
builder.Services.AddDistributedMemoryCache(); // ← In-memory placeholder (NOT for production)

// ── SMTP Settings ──
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));

// ── Application Services ──
builder.Services.AddScoped<IAuthService, AuthService>();

// ── Infrastructure Services ──
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

