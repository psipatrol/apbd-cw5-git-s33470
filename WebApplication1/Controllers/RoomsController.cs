using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        
        [HttpGet]
        public IActionResult GetRooms([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
        {
            var query = DataStorage.Rooms.AsEnumerable();
            
            if (minCapacity.HasValue) 
                query = query.Where(r => r.Capacity >= minCapacity.Value);
            
            if (hasProjector.HasValue) 
                query = query.Where(r => r.HasProjector == hasProjector.Value);
            
            if (activeOnly.HasValue && activeOnly.Value) 
                query = query.Where(r => r.IsActive);

            return Ok(query.ToList());
        }
        
        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetRoom(int id)
        {
            var room = DataStorage.Rooms.FirstOrDefault(x => x.Id == id);
            if (room == null)
                return NotFound($"Pokoju id:{id} nie znaleziono");
            return Ok(room);
        }
        
        [HttpGet]
        [Route("building/{buildingCode}")]
        public IActionResult GetRoomByBuilding(string buildingCode)
        {
            var rooms = DataStorage.Rooms
                .Where(x => string.Equals(x.BuildingCode, buildingCode, StringComparison.OrdinalIgnoreCase))
                .ToList();
            return Ok(rooms);
        }

        [HttpPost]
        public IActionResult CreateRoom([FromBody] Room room)
        {
            room.Id = DataStorage.Rooms.Any() ? DataStorage.Rooms.Max(x => x.Id) + 1 : 1;
            DataStorage.Rooms.Add(room);
            return CreatedAtAction(
                nameof(GetRoom),
                new { id = room.Id },
                room
            );
        }

        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateRoom([FromRoute] int id, [FromBody] Room updatedRoom)
        {
            var room = DataStorage.Rooms.FirstOrDefault(x => x.Id == id);
            if (room == null)
                return NotFound($"Room with id {id} not found");
            
            room.Name = updatedRoom.Name;
            room.Capacity = updatedRoom.Capacity;
            room.IsActive = updatedRoom.IsActive;
            room.HasProjector = updatedRoom.HasProjector;
            room.BuildingCode = updatedRoom.BuildingCode;
            room.Floor =  updatedRoom.Floor;
            
            return Ok(room);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteRoom([FromRoute] int id)
        {
            var room = DataStorage.Rooms.FirstOrDefault(x => x.Id == id);
            if (room == null)
                return NotFound($"Room with id {id} not found");
            
            bool cantDelete = DataStorage.Reservations.Any(r => r.RoomId == id && r.Date >= DateOnly.FromDateTime(DateTime.Now));

            if (cantDelete)
                return Conflict($"Room with id {id} cannot be deleted");
            
            DataStorage.Rooms.Remove(room);
            return NoContent();
        }
        
    }
}
