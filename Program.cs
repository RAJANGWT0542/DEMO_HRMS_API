using HRManagement.API.Data;
using HRManagement.API.Helpers;
using HRManagement.API.Interfaces;
using HRManagement.API.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register DbContext with the connection string
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Dapper context, repositories and JWT helper
builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddSingleton<JwtTokenGenerator>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

app.MapControllers();

// Test database connection and print status to console
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        if (dbContext.Database.CanConnect())
        {
            Console.WriteLine("========================================");
            Console.WriteLine("Database connected successfully!");
            Console.WriteLine("Database: demoLab_Live");
            Console.WriteLine("========================================");
        }
        else
        {
            Console.WriteLine("========================================");
            Console.WriteLine("Database connection failed!");
            Console.WriteLine("========================================");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("========================================");
        Console.WriteLine($"Database connection error: {ex.Message}");
        Console.WriteLine("========================================");
    }
}

// Start the app and print Swagger URL to console
app.Start();

if (app.Environment.IsDevelopment())
{
    var baseUrl = app.Urls.FirstOrDefault();
    var swaggerUrl = $"{baseUrl}/swagger";
    Console.WriteLine("========================================");
    Console.WriteLine($"Swagger is available at: {swaggerUrl}");
    Console.WriteLine("========================================");
}

app.WaitForShutdown();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

