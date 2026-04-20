using WebApplication1.Models;

namespace WebApplication1.Data;

public static class DataStorage
{
    public static List<Reservation> Reservations { get; } =
    [
        new Reservation
        {
            Id = 1,
            RoomId = 1,
            OrganizerName = "Adam",
            Date = new DateOnly(2000, 1, 1),
            EndTime = new TimeOnly(12, 1, 5),
            StartTime = new TimeOnly(1, 1, 3),
            Status = "Active",
            Topic = "piwko"
        },

        new Reservation
        {
            Id = 2,
            RoomId = 2,
            OrganizerName = "Tomek",
            Date = new DateOnly(2000, 1, 1),
            EndTime = new TimeOnly(12, 1, 5),
            StartTime = new TimeOnly(1, 1, 3),
            Status = "Active",
            Topic = "piwko"
        },

        new Reservation
        {
            Id = 3,
            RoomId = 3,
            OrganizerName = "Ja",
            Date = new DateOnly(2000, 1, 1),
            EndTime = new TimeOnly(21, 1, 5),
            StartTime = new TimeOnly(1, 1, 3),
            Status = "Active",
            Topic = "piwko"
        }

    ];

    public static List<Room> Rooms { get; } =
    [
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
        }

    ];

}