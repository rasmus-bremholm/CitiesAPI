using CitiesApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace CitiesApi.Data;

// ponytail: reruns the same reset on startup and hourly instead of a separate seed path — test API, data is disposable
public class CitiesResetService(IServiceScopeFactory scopeFactory) : BackgroundService
{
   private static readonly TimeSpan ResetInterval = TimeSpan.FromHours(1);

   protected override async Task ExecuteAsync(CancellationToken stoppingToken)
   {
      using var timer = new PeriodicTimer(ResetInterval);
      do
      {
         await ResetAsync(stoppingToken);
      } while (await timer.WaitForNextTickAsync(stoppingToken));
   }

   private async Task ResetAsync(CancellationToken ct)
   {
      using var scope = scopeFactory.CreateScope();
      var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

      var json = await File.ReadAllTextAsync("Data/Cities.json", ct);
      var cities = JsonSerializer.Deserialize<List<City>>(json) ?? [];

      await context.Cities.ExecuteDeleteAsync(ct);
      context.Cities.AddRange(cities);
      await context.SaveChangesAsync(ct);
   }
}
