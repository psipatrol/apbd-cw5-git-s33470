using WebApplication1.Models;

namespace WebApplication1.Data;

public static class DataStorage
{
    public static int current_id = 0;
    public static List<Reservation> Reservations { get; } =
    [
        new Reservation
        {
            Id = 9001,
            RoomId = 9001,
            OrganizerName = "Adam",
            Date = new DateOnly(2000, 1, 1),
            EndTime = new TimeOnly(12, 1, 5),
            StartTime = new TimeOnly(1, 1, 3),
            Status = "confirmed",
            Topic = "piwko"
        },
        new Reservation
        {
            Id = 9002,
            RoomId = 9002,
            OrganizerName = "Tomek",
            Date = new DateOnly(2000, 2, 1),
            EndTime = new TimeOnly(12, 1, 5),
            StartTime = new TimeOnly(1, 1, 3),
            Status = "confirmed",
            Topic = "piwko"
        },
        new Reservation
        {
            Id = 9003,
            RoomId = 9003,
            OrganizerName = "Kacper",
            Date = new DateOnly(2000, 3, 1),
            EndTime = new TimeOnly(21, 1, 5),
            StartTime = new TimeOnly(1, 1, 3),
            Status = "confirmed",
            Topic = "piwko"
        },
        new Reservation
        {
            Id = 9004,
            RoomId = 9005,
            OrganizerName = "Kuzyn",
            Date = new DateOnly(2000, 4, 1),
            EndTime = new TimeOnly(21, 1, 5),
            StartTime = new TimeOnly(1, 1, 3),
            Status = "confirmed",
            Topic = "piwko"
        }

    ];

    public static List<Room> Rooms { get; } =
    [
        new Room
        {
            Id = 9001,
            Name = "Blue Room",
            BuildingCode = "A",
            Floor = 1,
            Capacity = 32,
            HasProjector = true,
            IsActive = true
        },

        new Room
        {
            Id = 9002,
            Name = "Yellow Room",
            BuildingCode = "48",
            Floor = 3,
            Capacity = 6,
            HasProjector = false,
            IsActive = true
        },

        new Room
        {
            Id = 9003,
            Name = "Cyan Room",
            BuildingCode = "A",
            Floor = 1,
            Capacity = 48,
            HasProjector = false,
            IsActive = true
        },
        
        new Room
        {
            Id = 9004,
            Name = "REDRUM",
            BuildingCode = "Z",
            Floor = 3,
            Capacity = 1,
            HasProjector = false,
            IsActive = false
        },
        
        new Room
        {
            Id = 9005,
            Name = "Pearl Room",
            BuildingCode = "B",
            Floor = 2,
            Capacity = 24,
            HasProjector = true,
            IsActive = true
        }

    ];

    public static int GetNextRoomId()
    {
        return current_id++;
    }

}