
using Microsoft.EntityFrameworkCore;
using UserRolePermissiondev.DataAccess.Data;
using UserRolePermissiondev.DependancyInjection;

var builder = WebApplication.CreateBuilder(args);

// 1. Controllers
builder.Services.AddControllers();

// 2. Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Database connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseOracle(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
    .EnableSensitiveDataLogging()
    .LogTo(Console.WriteLine, LogLevel.Information)
);

// 4. CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("UserRolePermissionUI", policy =>
    {
        policy
            .WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
            

    }); 
});

// 5. Register application services
builder.Services.AddApplicationServices();

var app = builder.Build();

// 6. Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 7. Middleware
app.UseHttpsRedirection();
app.UseCors("UserRolePermissionUI");
app.UseAuthentication();
app.UseAuthorization();

// 8. Map controllers
app.MapControllers();

app.Run();
            