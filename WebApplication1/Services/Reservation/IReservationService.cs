using WebApplication1.DTOs.Reservation;

namespace WebApplication1.Services.Reservation;

public interface IReservationService
{
    IEnumerable<ReservationDto> GetAll(string? date = null, string? status = null, int? roomId = null);
    ReservationDto GetById(int id);
    ReservationDto Add(CreateReservationDto reservation);
    ReservationDto Update(int id, UpdateReservationDto reservation);
    void Delete(int id);
}