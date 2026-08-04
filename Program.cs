using CitiesApi.Data;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=Data/cities.db"));

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
   options.AddDefaultPolicy(policy =>
   {
      policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
   });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
   var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
   var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
   options.IncludeXmlComments(xmlPath);
});
builder.Services.AddHostedService<CitiesResetService>();
var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
   scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}
app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
