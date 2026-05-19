using Microsoft.EntityFrameworkCore;
using ZemedelskaPujcovna.Models;

var builder = WebApplication.CreateBuilder(args);

// Registrace databázového kontextu do DI kontejneru
builder.Services.AddDbContext<ZemedelskaPujcovnaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

// Zapnutí základních služeb pro autentizaci a autorizaci
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();