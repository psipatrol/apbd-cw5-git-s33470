using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private static List<Room> _rooms = new List<Room>()
        {
            new Room
            {
                Id = 1,
                Name = "Thomas",
                BuildingCode = "THS",
                Floor = 3,
                Capacity = 8,
                HasProjector = true,
                IsActive = true
            },
            new Room
            {
                Id = 2,
                Name = "Adam",
                BuildingCode = "ADM",
                Floor = 3,
                Capacity = 6,
                HasProjector = false,
                IsActive = false
            },
            new Room
            {
                Id = 3,
                Name = "Ja",
                BuildingCode = "WTR",
                Floor = 3,
                Capacity = 7,
                HasProjector = true,
                IsActive = false
            },
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_rooms);
        }
        
        [HttpGet]
        [Route("api/[controller]/{id}")]
        public IActionResult Get(int id)
        {
            return Ok(_rooms.FirstOrDefault(x => x.Id == id));
        }
    }
}
