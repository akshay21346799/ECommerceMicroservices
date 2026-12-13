using MediatR;
using Microsoft.EntityFrameworkCore;
using Product.Application.Mappings;
using Product.Application.Services;
using Product.Domain.Interfaces;
using Product.Infrastructure.Persistence;
using Product.Infrastructure.Repositories;
using Product.Infrastructure.Services;
using Product.Application.Features.Products.Queries.GetAllProducts;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(GetAllProductsQuery).Assembly);
});
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService,ProductService>();
builder.Services.AddAutoMapper(typeof(ProductMappingProfile));
var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();