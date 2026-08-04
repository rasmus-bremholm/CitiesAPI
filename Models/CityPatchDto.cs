using System.ComponentModel.DataAnnotations;

namespace CitiesApi.Models;

public class CityPatchDto {
   [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be atleast 2 characters.")]
   public string? Name {get; set;}
   [Range(1,100000000, ErrorMessage = " Population must be between 1 and 100 million")]
   public int? Population {get; set;}
}
