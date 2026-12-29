using Microsoft.EntityFrameworkCore;
using SchoolMS.Models;
using SchoolMS.Repos.Implementations;
using SchoolMS.Repos.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container

builder.Services.AddDbContext<dbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("conn")
    )
);

// Repositories

builder.Services.AddScoped<IGenericRepo<Staff>, GenericRepo<Staff>>();
builder.Services.AddScoped<IGenericRepo<Departement>, GenericRepo<Departement>>();
builder.Services.AddScoped<IGenericRepo<Room>, GenericRepo<Room>>();
builder.Services.AddScoped<IGenericRepo<Guest>, GenericRepo<Guest>>();
builder.Services.AddScoped<IGuestRepo, GuestRepo>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Controllers

builder.Services.AddControllers();

// OpenAPI

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Swagger UI

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "SchoolMS API");
    });
}

// Configure the HTTP request pipeline

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

//https://localhost:7117/swagger