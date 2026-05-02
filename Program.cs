using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using ConnectPeople.IService;
using ConnectPeople.Services;
using ConnectPeople.IRepository;
using ConnectPeople.Repository;
using ConnectPeople.Data;


var builder = WebApplication.CreateBuilder(args);

// connect with database
builder.Services.AddDbContext<ConnectPeopleDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Add Controllers
builder.Services.AddControllers();

// Add services
builder.Services.AddScoped<IAuthService, AuthService>();

// Add Repository
builder.Services.AddScoped<IAuthRepository, AuthRepository>();


var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();
app.MapGet("/", () => "API is running");
app.Run();