using System.ComponentModel.DataAnnotations;

namespace KenyanTransportAPI.Models;

public class Route
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(20)]
    public string RouteNumber { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public ICollection<Stage> Stages { get; set; } = new List<Stage>();
    public ICollection<Fare> Fares { get; set; } = new List<Fare>();
}
