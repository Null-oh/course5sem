using TariffService.Data;
using TariffService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IKafkaClient, KafkaClient>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITariffService, TariffService.Services.TariffService>();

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

//автосоздание БД и таблиц при запуске
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    
    try
    {
        dbContext.Database.EnsureCreated();
        Console.WriteLine("Tariff database checked/created successfully");
        
        //тестовые данные
        if (!dbContext.Tariffs.Any())
        {
            dbContext.Tariffs.AddRange(
                new TariffService.Models.Tariff
                {
                    Uid = Guid.NewGuid().ToString(),
                    Name = "Basic",
                    Minutes = 100,
                    Messages = 50,
                    Internet = 5.0f
                },
                new TariffService.Models.Tariff
                {
                    Uid = Guid.NewGuid().ToString(),
                    Name = "Premium",
                    Minutes = 500,
                    Messages = 200,
                    Internet = 20.0f
                },
                new TariffService.Models.Tariff
                {
                    Uid = Guid.NewGuid().ToString(),
                    Name = "Unlimited",
                    Minutes = -1, //-1 означает безлимит
                    Messages = -1,
                    Internet = 50.0f
                }
            );
            await dbContext.SaveChangesAsync();
            Console.WriteLine(" Added sample tariff data");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Error creating database: {ex.Message}");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseAuthorization();
app.MapControllers();

Console.WriteLine("TariffService started on: http://localhost:5003");
app.Run();