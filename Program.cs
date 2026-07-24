using CitiesApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=Data/cities.db"));

builder.Services.AddControllers();
builder.Services.AddHostedService<CitiesResetService>();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
   scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.MapControllers();

app.Run();
