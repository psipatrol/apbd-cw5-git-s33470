using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController() : ControllerBase
    {

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetReservationById(int id)
        {
            var reservation = DataStorage.Reservations.FirstOrDefault(r => r.Id == id);
            if (reservation == null) return NotFound($"Nie znaleziono rezerwacji o id: {id}");
        
            return Ok(reservation);
        }

        [HttpGet]
        public IActionResult GetReservation([FromQuery] DateOnly? date, [FromQuery] string? status, [FromQuery] int? roomId)
        {
            var query = DataStorage.Reservations.AsEnumerable();

            if (date.HasValue) 
                query = query.Where(r => r.Date == date.Value);
            
            if (!string.IsNullOrEmpty(status)) 
                query = query.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
            
            if (roomId.HasValue) 
                query = query.Where(r => r.RoomId == roomId.Value);

            return Ok(query.ToList());
        }

        [HttpPost]
        public IActionResult CreateReservation([FromBody] Reservation reservation)
        {
            if (reservation.EndTime <= reservation.StartTime)
                return BadRequest("Rezerwacja kończy się zbyt wcześnie");
            var room = DataStorage.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        
            if (room == null) 
                return NotFound("Wskazany pokój nie istnieje");
            
            if (!room.IsActive) 
                return Conflict("Nie można utworzyć rezerwacji");
            
            if (HasTimeConflict(reservation.RoomId, reservation.Date, reservation.StartTime, reservation.EndTime))
                return Conflict("Pokój jest już zarezerwowany");

            reservation.Id = DataStorage.Reservations.Any() ? DataStorage.Reservations.Max(r => r.Id) + 1 : 1;
            DataStorage.Reservations.Add(reservation);
        
            return CreatedAtAction(nameof(GetReservation), new { id = reservation.Id }, reservation);
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateReservation([FromRoute] int id, [FromBody] Reservation updatedReservation)
        {
            if (updatedReservation.EndTime <= updatedReservation.StartTime)
                return BadRequest("Rezerwacja kończy się zbyt wcześnie");
                
            var reservation = DataStorage.Reservations.FirstOrDefault(r => r.Id == id);
            if (reservation == null) return NotFound($"Nie znaleziono rezerwacji o id: {id}");

            var room = DataStorage.Reservations.AsEnumerable()
                .Where(res => res.Id == id)
                .Join(DataStorage.Rooms,
                    res => res.Id,
                    rm => rm.Id = id,
                    (res, rm) => rm
                )
                .ToList().First();
            if (room == null) 
                return NotFound("Wskazany pokój nie istnieje");
            
            if (!room.IsActive) 
                return Conflict("Nie można przypisać rezerwacji");
         
            if (HasTimeConflict(updatedReservation.RoomId, updatedReservation.Date, updatedReservation.StartTime, updatedReservation.EndTime, id))
                return Conflict("Pokój jest już zarezerwowany");
            
            reservation.RoomId = updatedReservation.RoomId;
            reservation.OrganizerName = updatedReservation.OrganizerName;
            reservation.Topic = updatedReservation.Topic;
            reservation.Date = updatedReservation.Date;
            reservation.StartTime = updatedReservation.StartTime;
            reservation.EndTime = updatedReservation.EndTime;
            reservation.Status = updatedReservation.Status;

            return Ok(reservation);
        }
        
        [HttpDelete("{id:int}")]
        public IActionResult DeleteReservation([FromRoute] int id)
        {
            var reservation = DataStorage.Reservations.FirstOrDefault(r => r.Id == id);
            if (reservation == null) return NotFound($"Nie znaleziono rezerwacji o id: {id}");

            DataStorage.Reservations.Remove(reservation);
            return NoContent();
        }
        
        private bool HasTimeConflict(int roomId, DateOnly date, TimeOnly start, TimeOnly end, int? excludeReservationId = null)
        {
            return DataStorage.Reservations.Any(r => 
                    r.RoomId == roomId && 
                    r.Date == date && 
                    r.Id != excludeReservationId && 
                    r.StartTime < end &&
                    r.EndTime > start
            );
        }
    }
}
