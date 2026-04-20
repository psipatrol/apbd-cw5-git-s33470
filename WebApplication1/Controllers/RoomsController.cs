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
        public IActionResult GetRooms()
        {
            return Ok(_rooms.ToList());
        }
        
        [HttpGet]
        [Route("{id:int}")]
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

        [HttpPost]
        public IActionResult CreateRoom([FromBody] Room room)
        {
            _rooms.Add(room);
            return CreatedAtRoute(
                "GetRoomById", 
                new { id = room.Id }, 
                room);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateRoom([FromRoute] int id, [FromBody] Room room)
        {
            return Ok(_rooms.FirstOrDefault(x => x.Id == id));
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteRoom([FromRoute] int id)
        {
            _rooms.Remove(
                _rooms.FirstOrDefault(x => x.Id == id)
            );
            return NoContent();
        }
        
    }
}
