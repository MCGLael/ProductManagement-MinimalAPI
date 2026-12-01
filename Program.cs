using Microsoft.EntityFrameworkCore;
using MinimalASPWEB.Data;
using MinimalASPWEB.Endpoints;
using MinimalASPWEB.Models;
using MinimalASPWEB.Services;
using MinimalASPWEB.ValidationProduct;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddTransient<ValidateProduct>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    )
);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();



app.MapProductEndpoints();

app.Run(); 
