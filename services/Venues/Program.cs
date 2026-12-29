using Microsoft.EntityFrameworkCore;
using Venues.Data;
using Venues.Enums;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<VenuesDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("VenuesDatabase"),
        npgsqlOptions =>
        {
            npgsqlOptions.UseNetTopologySuite();

            npgsqlOptions.MapEnum<BusinessStatus>("business_status");
            npgsqlOptions.MapEnum<PriceLevel>("price_level");
        }
    )
);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.Run();
