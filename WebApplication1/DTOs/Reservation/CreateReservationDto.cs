using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs.Reservation;

public class CreateReservationDto
{
    [Required]
    public int Id { get; set; }
    [Required]
    public int RoomId { get; set; }
    [MaxLength(100), Required]
    public string OrganizerName { get; set; } = string.Empty;
    [MaxLength(100), Required]
    public string Topic { get; set; } = string.Empty;
    [MaxLength(100), Required]
    public DateTime Date { get; set; }
    [Required]
    public DateTime StartDate { get; set; }
    [Required]
    public DateTime EndDate { get; set; }
    [Required]
    public string Status { get; set; } = string.Empty;
}