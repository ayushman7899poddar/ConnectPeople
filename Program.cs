using Microsoft.EntityFrameworkCore;
using ConnectPeople.IService;
using ConnectPeople.Services;
using ConnectPeople.IRepository;
using ConnectPeople.Repository;
using ConnectPeople.Data;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using ConnectPeople.helpers;

var builder = WebApplication.CreateBuilder(args);

// DB Connection
builder.Services.AddDbContext<ConnectPeopleDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Add Controllers
builder.Services.AddControllers();

// JWT Config Binding
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt")
);

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<TokenService>();

// Repository
builder.Services.AddScoped<IAuthRepository, AuthRepository>();

// Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();

var key = Encoding.UTF8.GetBytes(jwtSettings.Key);

builder.Services.AddAuthentication("JwtBearer")
    .AddJwtBearer("JwtBearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Middleware (ORDER IS IMPORTANT)
app.UseHttpsRedirection();

app.UseAuthentication();   
app.UseAuthorization();

app.MapControllers();

app.MapGet("/", () => "API is running");

app.Run();