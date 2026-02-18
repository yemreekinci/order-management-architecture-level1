using Microsoft.EntityFrameworkCore;
using OrderManagement.Api.Data;
using OrderManagement.Api.Repositories;
using OrderManagement.Api.Repositories.Interfaces;
using OrderManagement.Api.Services;
using OrderManagement.Api.Services.Interfaces;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// OpenAPI / Scalar
builder.Services.AddOpenApi();

// DbContext (MSSQL örneği)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Repository DI
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Service DI
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

// OpenAPI UI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Middleware
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
