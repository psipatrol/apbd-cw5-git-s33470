using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs.Room;

public class UpdateRoomDto
{
    [Required]
    public int Id { get; set; }
    [MaxLength(100), Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    public string BuildingCode { get; set; } = string.Empty;
    [Required]
    public int Floor { get; set; }
    [Required]
    public int Capacity { get; set; }
    [Required]
    public bool HasProjector { get; set; }
    [Required]
    public bool IsActive { get; set; }
}