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
        [Route("{id}")]
        public IActionResult GetRoomById(int id)
        {
            var room = _rooms.FirstOrDefault(x => x.Id == id);
            if (room == null)
                return NotFound($"Room with id {id} not found");
            return Ok(room);
        }
        
        [HttpGet]
        [Route("building/{buildingCode}")]
        public IActionResult GetRoomByBuilding(string buildingCode)
        {
            var rooms = _rooms.Where(x => x.BuildingCode == buildingCode).ToList();
            return Ok(rooms);
        }
        
        [HttpGet]
        public IActionResult GetRooms(
            [FromQuery] string? name,
            [FromQuery] int? capacity,
            [FromQuery] bool? hasProjector,
            [FromQuery] bool? isActive
        )
        {
            var query = _rooms.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(x => x.Name.ToLower().Contains(name.ToLower())).ToList();
            }

            if (capacity.HasValue)
            {
                query = query.Where(x => x.Capacity >= capacity).ToList();
            }

            if (hasProjector.HasValue)
            {
                query = query.Where(x => x.HasProjector == hasProjector.Value).ToList();
            }

            if (isActive.HasValue)
            {
                query = query.Where(x => x.IsActive == isActive.Value).ToList();
            }
            
            return Ok(query.ToList());
        }
    }
}
