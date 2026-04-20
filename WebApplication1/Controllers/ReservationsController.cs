using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs.Reservation;
using WebApplication1.Services.Reservation;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController(IReservationService service) : ControllerBase
    {

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetReservationById(int id)
        {
            try
            {
                return Ok(service.GetById(id));
            }
            catch (Exception e)
            {
                return NotFound(e.Message);
            }
        }

        [HttpGet]
        public IActionResult GetReservation([FromQuery] string? date, [FromQuery] string? status, [FromQuery] int? roomId)
        {
            try
            {
                return Ok(service.GetAll(date, status, roomId));
            }
            catch (Exception e)
            {
                return NotFound(e.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateReservation([FromBody] CreateReservationDto reservation)
        {
            var createdReservation = service.Add(reservation);
       
            return CreatedAtAction(
                nameof(GetReservationById),
                new { id = createdReservation.Id },
                createdReservation
            );
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateReservation([FromRoute] int id, [FromBody] UpdateReservationDto reservation)
        {
            try
            {
                return Ok(service.Update(id, reservation));
            }
            catch (Exception e)
            {
                return NotFound(e.Message);
            }
        }
        
        [HttpDelete("{id:int}")]
        public IActionResult DeleteReservation([FromRoute] int id)
        {
            try
            {
                service.Delete(id);
                return NoContent();
            }
            catch (Exception e)
            {
                return NotFound(e.Message);
            }
        }
    }
}
