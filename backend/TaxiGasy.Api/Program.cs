using Microsoft.EntityFrameworkCore;
using TaxiGasy.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        o => o.UseNetTopologySuite()
    ));

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();