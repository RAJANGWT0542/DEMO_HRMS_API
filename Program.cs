using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using StackExchange.Redis;
using HRManagement.API.Service;
using HRManagement.API.Data;
using HRManagement.API.Helpers;
using HRManagement.API.Interfaces;
using HRManagement.API.Repository;
using Microsoft.EntityFrameworkCore;

using log4net.Config;
using System.IO;
using HRManagement.API.Middlewares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using HRManagement.API.Repositories;
using HRManagement.Interfaces;
using YourProject.Repositories;
using HRManagement.API.Repositories.Interfaces;
using HRManagement.API.AI.Authorization;
using HRManagement.API.AI.Orchestrator;
using HRManagement.API.AI.Providers;
using HRManagement.API.AI.Registry;
using HRManagement.API.AI.Tools;
using dotenv.net;
using CloudinaryDotNet;


var builder = WebApplication.CreateBuilder(args);
// Listen on all network interfaces
builder.WebHost.UseUrls("http://0.0.0.0:5006");

var redisConnection =
    builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var options =
        ConfigurationOptions.Parse(redisConnection!);

    options.AbortOnConnectFail = false;

    return ConnectionMultiplexer.Connect(options);
});

builder.Services.AddScoped<IRedisService, RedisService>();

// Configure log4net
XmlConfigurator.Configure(new FileInfo("log4net.config"));

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configure Swagger with JWT Bearer Authorization support
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "HRManagement API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below. Example: \"Bearer 12345abcdef\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
});

builder.Services.AddCors();

// JWT Authentication Configuration
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            string? authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(authHeader))
            {
                if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    context.Token = authHeader.Substring("Bearer ".Length).Trim();
                }
                else
                {
                    context.Token = authHeader.Trim();
                }
            }
            return Task.CompletedTask;
        },
        OnAuthenticationFailed = context =>
        {
            if (context.Exception is SecurityTokenExpiredException)
            {
                context.Response.Headers.Append("Token-Expired", "true");
            }
            return Task.CompletedTask;
        },
        OnChallenge = async context =>
        {
            context.HandleResponse();
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";

            bool isExpired = context.AuthenticateFailure is SecurityTokenExpiredException ||
                             context.Response.Headers.ContainsKey("Token-Expired");

            var response = new
            {
                Status = 0,
                Message = isExpired ? "Token expired" : "Token expired"
            };

            await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
        }
    };
});

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection
builder.Services.AddSingleton<DapperContext>();

builder.Services.AddSingleton<JwtTokenGenerator>();
builder.Services.AddHttpClient();
// env
DotEnv.Load();

// Cloudinary Configuration
var cloudName = Environment.GetEnvironmentVariable("CLOUDINARY_CLOUD_NAME")
    ?? builder.Configuration["Cloudinary:CloudName"];

var apiKey = Environment.GetEnvironmentVariable("CLOUDINARY_API_KEY")
    ?? builder.Configuration["Cloudinary:ApiKey"];

var apiSecret = Environment.GetEnvironmentVariable("CLOUDINARY_API_SECRET")
    ?? builder.Configuration["Cloudinary:ApiSecret"];

if (string.IsNullOrWhiteSpace(cloudName) ||
    string.IsNullOrWhiteSpace(apiKey) ||
    string.IsNullOrWhiteSpace(apiSecret))
{
    throw new InvalidOperationException("Cloudinary configuration is missing.");
}

var cloudinaryAccount = new Account(cloudName, apiKey, apiSecret);
var cloudinary = new Cloudinary(cloudinaryAccount);
cloudinary.Api.Secure = true;
builder.Services.AddSingleton(cloudinary);
builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();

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
builder.Services.AddScoped<IEmployeePermissionRepository, EmployeePermissionRepository>();
builder.Services.AddScoped<IDutyRosterRepository, DutyRosterRepository>();
builder.Services.AddScoped<ICandidateInterviewRepository, CandidateInterviewRepository>();
builder.Services.AddScoped<IAnnouncementRepository, AnnouncementRepository>();
builder.Services.AddScoped<IEmployee360Repository, Employee360Repository>();
builder.Services.AddScoped<IEmployeeAdvanceRepository, EmployeeAdvanceRepository>();
builder.Services.AddScoped<IEmployeeSalarySlipPasswordRepository, EmployeeSalarySlipPasswordRepository>();
builder.Services.AddScoped<ITrainingContentModuleRepository, TrainingContentModuleRepository>();
builder.Services.AddScoped<ISignaturesMasterRepository, SignaturesMasterRepository>();
builder.Services.AddScoped<IEmployeeExpenseRepository, EmployeeExpenseRepository>();
builder.Services.AddScoped<IAssetsRepository, AssetsRepository>();
builder.Services.AddScoped<IMenuPermissionRepository, MenuPermissionRepository>();
builder.Services.AddScoped<ICalendarRepository, CalendarRepository>();

// AI Agent, Providers & Factory Setup
builder.Services.AddSingleton<HrmsAuthorizationService>();
builder.Services.AddScoped<HrmsEmployeeTools>();
builder.Services.AddScoped<HrmsAttendanceTools>();
builder.Services.AddScoped<HrmsLeaveTools>();
builder.Services.AddScoped<HrmsPayrollAndHolidayTools>();
builder.Services.AddScoped<HrmsWorkArrangementTools>();
builder.Services.AddScoped<HrmsTrainingTools>();
builder.Services.AddScoped<HrmsAssetsAndExpensesTools>();
builder.Services.AddScoped<HrmsRecruitmentAndRosterTools>();
builder.Services.AddScoped<HrmsCalendarTools>();
builder.Services.AddScoped<HrmsToolRegistry>();

// Register Providers & Factory
builder.Services.AddScoped<OpenAiLlmProvider>();
builder.Services.AddScoped<GeminiLlmProvider>();
builder.Services.AddScoped<ILlmProviderFactory, LlmProviderFactory>();
builder.Services.AddScoped<ILlmProvider>(sp => sp.GetRequiredService<ILlmProviderFactory>().GetProvider());

builder.Services.AddScoped<HrmsAgentOrchestrator>();

var app = builder.Build();

app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());

// Use the Exception Handling Middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger is enabled in every environment so it is available after IIS deployment.
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

Console.WriteLine();
Console.WriteLine("API is available at:");
Console.WriteLine("  Local:   http://localhost:5006/swagger");

foreach (var networkInterface in NetworkInterface.GetAllNetworkInterfaces())
{
    if (networkInterface.OperationalStatus != OperationalStatus.Up ||
        networkInterface.NetworkInterfaceType == NetworkInterfaceType.Loopback)
    {
        continue;
    }

    foreach (var address in networkInterface.GetIPProperties().UnicastAddresses
        .Select(unicast => unicast.Address)
        .Where(address => address.AddressFamily == AddressFamily.InterNetwork &&
                          !IPAddress.IsLoopback(address)))
    {
        Console.WriteLine($"  Network: http://{address}:5006/swagger");
    }
}

Console.WriteLine("Use the Network URL from a device connected to the same Wi-Fi.");
Console.WriteLine();

// Database Connection Test
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        if (dbContext.Database.CanConnect())
        {
            Console.WriteLine("Database connected successfully!");
        }
        else
        {
            Console.WriteLine("Database connection failed!");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database connection error: {ex.Message}");
    }
}

app.Run();
