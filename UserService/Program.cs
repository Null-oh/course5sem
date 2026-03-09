using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using UserService.Data;
using UserService.Services;
using UserService.Workers;
using UserService.Helpers;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false);

var jwtSettings = builder.Configuration.GetSection("Jwt");
var keyString = jwtSettings["Key"] ?? "super-secret-key-at-least-32-chars-long-here";
var key = Encoding.ASCII.GetBytes(keyString);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"] ?? "UserService",
        ValidAudience = jwtSettings["Audience"] ?? "MobileClient",
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserService, UserService.Services.UserService>();
builder.Services.AddScoped<IUserDataUpdateService, UserDataUpdateService>(); // Изменено с Singleton на Scoped
builder.Services.AddSingleton<IKafkaClient, KafkaClient>();
builder.Services.AddSingleton<JwtHelper>();

builder.Services.AddHostedService<BalanceDataUpdateWorker>();
builder.Services.AddHostedService<TariffDataUpdateWorker>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    
    try
    {
        await dbContext.Database.EnsureCreatedAsync();
        Console.WriteLine("User database checked/created successfully");
        
        //тестовый пользователь
        if (!dbContext.Users.Any())
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("admin123");
            
            dbContext.Users.Add(new UserService.Models.User
            {
                Uid = Guid.NewGuid().ToString(),
                Name = "Admin User",
                PhoneNumber = "+79991234567",
                PasswordHash = passwordHash,
                Balance = 1000.0f,
                TariffId = "0",
                CreatedAt = DateTime.UtcNow
            });
            
            await dbContext.SaveChangesAsync();
            Console.WriteLine("Added sample user data");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error creating database: {ex.Message}");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

Console.WriteLine("UserService started on: http://localhost:5001");
app.Run();