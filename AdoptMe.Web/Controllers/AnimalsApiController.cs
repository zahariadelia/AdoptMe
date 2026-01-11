using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdoptMe.Data;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AdoptMe.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnimalsApiController : ControllerBase
    {
        private readonly AdoptMeContext _context;

        public AnimalsApiController(AdoptMeContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAnimals()
        {
            var animals = await _context.Animals
                .Select(a => new {
                    a.Id,
                    a.Name,
                    a.Species,
                    a.Breed,
                    a.Age,
                    a.Description,
                    a.ImagePath,
                    a.Status,
                    ShelterName = a.Shelter != null ? a.Shelter.Name : "Nespecificat"
                })
                .ToListAsync();

            return Ok(animals);
        }
    }
}