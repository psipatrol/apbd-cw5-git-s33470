using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        private static List<Reservation> _reservations = new List<Reservation>()
        {
            new Reservation
            {
                Id = 1,
                RoomId = 1,
                OrganizerName = "Adam",
                Date = new DateTime(2000, 1, 1),
                EndDate = new DateTime(2000, 1, 5),
                StartDate = new DateTime(2000, 1, 3),
                Status = "Active",
                Topic = "piwko"
            },
            new Reservation
            {
                Id = 2,
                RoomId = 2,
                OrganizerName = "Tomek",
                Date = new DateTime(2000, 1, 1),
                EndDate = new DateTime(2000, 1, 5),
                StartDate = new DateTime(2000, 1, 3),
                Status = "Active",
                Topic = "piwko"
            },
            new Reservation
            {
                Id = 3,
                RoomId = 3,
                OrganizerName = "Ja",
                Date = new DateTime(2000, 1, 1),
                EndDate = new DateTime(2000, 1, 5),
                StartDate = new DateTime(2000, 1, 3),
                Status = "Active",
                Topic = "piwko"
            },
        };

        [HttpGet]
        [Route("{id}")]
        public IActionResult GetReservationById(int id)
        {
            var reservations = _reservations.FirstOrDefault(x => x.Id == id);
            if (reservations == null)
                return NotFound($"Reservation with id {id} not found");
            return Ok(reservations);
        }

        [HttpGet]
        public IActionResult GetReservation([FromQuery] string? date, [FromQuery] string? status, [FromQuery] int? roomId)
        {
            if (!roomId.HasValue && string.IsNullOrEmpty(date) && string.IsNullOrEmpty(status))
            {
                return Ok(_reservations.ToList());
            }
            
            var reservation = _reservations
                .Where(r => string.IsNullOrWhiteSpace(date) || r.Date.Equals(DateTime.Parse(date)))
                .Where (r => !roomId.HasValue || r.RoomId.Equals(roomId))
                .Where (r => string.IsNullOrWhiteSpace(status) ||  r.Status.Equals(status))
                .ToList();
            return Ok(reservation);
        }

        
        
    }
}
