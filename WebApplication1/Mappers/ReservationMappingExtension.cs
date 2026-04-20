using WebApplication1.DTOs.Reservation;
using WebApplication1.Models;

namespace WebApplication1.Mappers;

public static class ReservationMappingExtension
{
    public static ReservationDto ToDto(this Reservation dto)
    {
        return new ReservationDto
        {
            Id = dto.Id,
            RoomId = dto.RoomId,
            OrganizerName = dto.OrganizerName,
            Topic = dto.Topic,
            Date = dto.Date,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Status = dto.Status,
        };
    }
    
    public static Reservation ToDomain(this ReservationDto dto)
    {
        return new Reservation
        {
            Id = dto.Id,
            RoomId = dto.RoomId,
            OrganizerName = dto.OrganizerName,
            Topic = dto.Topic,
            Date = dto.Date,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Status = dto.Status,
        };
    }
    
    public static Reservation ToDomain(this CreateReservationDto dto)
    {
        return new Reservation
        {
            Id = dto.Id,
            RoomId = dto.RoomId,
            OrganizerName = dto.OrganizerName,
            Topic = dto.Topic,
            Date = dto.Date,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Status = dto.Status,
        };
    }
    
    public static Reservation ToDomain(this UpdateReservationDto dto)
    {
        return new Reservation
        {
            Id = dto.Id,
            RoomId = dto.RoomId,
            OrganizerName = dto.OrganizerName,
            Topic = dto.Topic,
            Date = dto.Date,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Status = dto.Status,
        };
    }
}