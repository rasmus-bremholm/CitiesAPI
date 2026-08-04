using Microsoft.AspNetCore.Mvc;
using CitiesApi.Models;
using System.Text.Json;
using System.IO;
using System.Threading.Tasks;
using CitiesApi.Data;
using Microsoft.EntityFrameworkCore;

namespace CitiesApi.Controllers;

[ApiController]
[Route("api/[controller]")]

public class CitiesController : ControllerBase
{


   private readonly AppDbContext _context;

   public CitiesController(AppDbContext context)
   {
      _context = context;
   }

   ///<summary>
   /// Returnerar hela listan av städer.
   ///</summary>
   [HttpGet]
   public async Task<ActionResult<IEnumerable<City>>> GetAllCities()
   {
      var cities = await _context.Cities.ToListAsync();
      if (cities.Count == 0)
      {
         return NotFound();
      }
      return Ok(cities);
   }

   ///<summary>
   /// Returnerar en stad.
   ///</summary>
   [HttpGet("{id}")]
   public async Task<ActionResult<City>> GetCity(int id)
   {
      var city = await _context.Cities.FindAsync(id);

      if (city == null)
      {
         return NotFound();
      }
      return Ok(city);
   }

   ///<summary>
   /// Lägg till en ny stad.
   ///</summary>
   [HttpPost]
   public async Task<ActionResult<City>> AddCity(City city)
   {
      city.Id = 0;
      try
      {
         _context.Cities.Add(city);
         await _context.SaveChangesAsync();
         return CreatedAtAction(nameof(GetCity), new { id = city.Id }, city);
      }
      catch (Exception ex)
      {
         return BadRequest(new { error = ex.Message });
      }
   }

   ///<summary>
   /// Tar bort en stad.
   ///</summary>
   [HttpDelete("{id}")]
   public async Task<ActionResult<City>> RemoveCity(int id)
   {
      var city = await _context.Cities.FindAsync(id);
      if (city == null)
      {
         return NotFound();
      }

      try
      {
         _context.Cities.Remove(city);
         await _context.SaveChangesAsync();
         return Ok(new { message = "City Deleted", city });
      }
      catch (Exception ex)
      {

         return BadRequest(new { error = ex.Message });
      }
   }

   ///<summary>
   /// Uppdatera informationen i en stad.
   ///</summary>
   [HttpPut("{id}")]
   public async Task<ActionResult<City>> UpdateCity(int id, City city)
   {
      var existingCity = await _context.Cities.FindAsync(id);
      if (existingCity == null)
      {
         return NotFound();
      }

      try
      {
         existingCity.Name = city.Name;
         existingCity.Population = city.Population;
         await _context.SaveChangesAsync();
         return Ok(new { message = "City Updated" });
      }
      catch (Exception ex)
      {
         return BadRequest(new { error = ex.Message });
      }
   }

   ///<summary>
   /// Uppdaterar en del av informationen av en stad.
   ///</summary>
   [HttpPatch("{id}")]
   public async Task<ActionResult<City>> PatchCity(int id, CityPatchDto patch)
   {
      var existingCity = await _context.Cities.FindAsync(id);
      if (existingCity == null)
      {
         return NotFound();
      }

      if (patch.Name is not null) existingCity.Name = patch.Name;
      if (patch.Population is not null) existingCity.Population = patch.Population.Value;

      try
      {
         await _context.SaveChangesAsync();
         return Ok(existingCity);
      }
      catch (Exception ex)
      {
         return BadRequest(new { error = ex.Message });
      }
   }
}
