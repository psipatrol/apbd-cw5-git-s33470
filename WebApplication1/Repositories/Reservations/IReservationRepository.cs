using WebApplication1.Models;

namespace WebApplication1.Repositories.Reservations;

public interface IReservationRepository
{
    IEnumerable<Reservation> GetAll(string? date = null, string? status = null, int? roomId = null);
    Reservation? GetById(int id);
    void Add(Reservation reservation);
    bool Update(Reservation reservation);
    void Remove(Reservation reservation);
    bool Exists(int id);

}