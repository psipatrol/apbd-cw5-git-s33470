using WebApplication1.Models;

namespace WebApplication1.Repositories.Reservations;

public class ReservationRepository : IReservationRepository
{
    private static int _nextId = 1;
    private readonly List<Reservation> _reservations = [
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
    ];
    
    public IEnumerable<Reservation> GetAll(string? date = null, string? status = null, int? roomId = null)
    {
        var query = _reservations.AsEnumerable();
        
        if (!string.IsNullOrWhiteSpace(date))
        {
            DateTime realDate = DateTime.Parse(date);
            query = _reservations.Where(r => r.Date.Date == realDate.Date);
        }
        
        if(!string.IsNullOrWhiteSpace(status))
            query = _reservations.Where(r => string.Equals(r.Status, status, StringComparison.OrdinalIgnoreCase));
        
        if (roomId.HasValue)
            query = _reservations.Where(r => r.RoomId == roomId.Value);
        
        return query.ToList();
    }

    public Reservation? GetById(int id)
    {
        return  _reservations.FirstOrDefault(r => r.Id == id);
    }

    public void Add(Reservation reservation)
    {
        reservation.Id = _nextId++;
        _reservations.Add(reservation);
    }

    public bool Update(Reservation reservation)
    {
        var existing = GetById(reservation.Id);
        if (existing == null)
            return false;
        
        existing.RoomId = reservation.RoomId;
        existing.OrganizerName = reservation.OrganizerName;
        existing.Topic = reservation.Topic;
        existing.Date = reservation.Date;
        existing.StartDate = reservation.StartDate;
        existing.EndDate = reservation.EndDate;
        existing.Status = reservation.Status;
        return true;
    }

    public void Remove(Reservation reservation)
    {
        _reservations.Remove(reservation);
    }

    public bool Exists(int id)
    {
        return _reservations.Any(r => r.Id == id);
    }
}