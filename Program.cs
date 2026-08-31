using HRManagement.API.Data;
using HRManagement.API.Helpers;
using HRManagement.API.Interfaces;
using HRManagement.API.Repository;
using HRManagement.API.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection
builder.Services.AddSingleton<DapperContext>();

builder.Services.AddSingleton<JwtTokenGenerator>();
builder.Services.AddHttpClient();

builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddSingleton<IHtmlToPdfService, HtmlToPdfService>();
builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();
builder.Services.AddScoped<IEmployeeDashboardRepository, EmployeeDashboardRepository>();
builder.Services.AddScoped<IHolidayRepository, HolidayRepository>();
builder.Services.AddScoped<IEmployeeLeaveRepository, EmployeeLeaveRepository>();
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<ICommonRepository, CommonRepository>();
builder.Services.AddScoped<IAdminHRRepository, AdminHRRepository>();
builder.Services.AddHttpClient<IOtpService, OtpService>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddSingleton<FirebaseNotificationService>();
builder.Services.AddScoped<IChangePasswordRepository, ChangePasswordRepository>();

var app = builder.Build();

// Swagger is enabled in every environment so it is available after IIS deployment.
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();


// Database Connection Test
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

app.Run();
