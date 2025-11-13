using System.ComponentModel.DataAnnotations;

namespace KenyanTransportAPI.Models;

public class Stage
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public double Latitude { get; set; }
    
    [Required]
    public double Longitude { get; set; }
    
    public int Order { get; set; }
    
    [MaxLength(200)]
    public string? Description { get; set; }
    
    public bool IsTerminal { get; set; } = false;
    
    // Foreign key
    public int RouteId { get; set; }
    public Route Route { get; set; } = null!;
    
    // Navigation properties
    public ICollection<Fare> FaresFrom { get; set; } = new List<Fare>();
    public ICollection<Fare> FaresTo { get; set; } = new List<Fare>();
}
