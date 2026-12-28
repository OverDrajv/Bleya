using Users.Extensions;
using Users.Grpc;
using Users.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddGrpc();

builder.Services.ConfigurePersistence(builder.Configuration);
builder.Services.ConfigureGrpcServices(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
    await context.Database.MigrateAsync();
}



app.UseAuthorization();

app.MapControllers();

app.MapGrpcService<UsersGrpcService>();

app.Run();
