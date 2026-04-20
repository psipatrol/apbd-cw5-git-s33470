using WebApplication1.DTOs.Reservation;
using WebApplication1.Mappers;
using WebApplication1.Repositories.Reservations;

namespace WebApplication1.Services.Reservation;

public class ReservationService(IReservationRepository repository) : IReservationService
{
    public IEnumerable<ReservationDto> GetAll(string? date = null, string? status = null, int? roomId = null)
    {
        return repository.GetAll(date, status, roomId).Select(reservation => reservation.ToDto());
    }

    public ReservationDto GetById(int id)
    {
        var reservation = repository.GetById(id);
        
        return reservation is null 
            ? throw new ArgumentNullException(nameof(reservation)) 
            : reservation.ToDto();
    }

    public ReservationDto Add(CreateReservationDto reservation)
    {
        var reservationToAdd = reservation.ToDomain();
        repository.Add(reservationToAdd);
        return reservationToAdd.ToDto();
    }

    public ReservationDto Update(int id, UpdateReservationDto reservation)
    {
        var reservationToUpdate = reservation.ToDomain();
        reservationToUpdate.Id = id;
        return repository.Update(reservationToUpdate) 
            ?  reservationToUpdate.ToDto()
            : throw new ArgumentNullException(nameof(reservationToUpdate));
    }

    public void Delete(int id)
    {
        var reservationToRemove = repository.GetById(id);
        if (reservationToRemove is null)
            throw new ArgumentNullException(nameof(reservationToRemove));
        repository.Remove(reservationToRemove);
    }
}