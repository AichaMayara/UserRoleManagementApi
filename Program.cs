using Microsoft.EntityFrameworkCore;
using UserRoleManagementApi.Data;
using Microsoft.OpenApi.Models;
using UserRoleManagementApi.Services.Implementations;
using UserRoleManagementApi.Services.Interfaces;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.WebHost.UseUrls("http://localhost:5000");

// 👉 CONFIGURE Swagger ici directement
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { 
        Title = "User Role Management API", 
        Version = "v1",
        Description = "API for managing users, roles and posts",
        Contact = new OpenApiContact
        {
            Name = "Your Name",
            Email = "your.email@example.com"
        }
    });
    
    // Include XML comments if available
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// Add your custom services

builder.Services.AddScoped<IPostService, PostService>(); // Your PostService
builder.Services.AddScoped<IUserService, UserService>(); // Your UserService
builder.Services.AddScoped<IRoleService, RoleService>(); // Your RoleService


// Add DB context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔴 ici on build
var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => 
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Role Management API v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
