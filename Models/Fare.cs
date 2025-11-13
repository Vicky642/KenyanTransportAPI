using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KenyanTransportAPI.Models;

public class Fare
{
    public int Id { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }
    
    public DateTime EffectiveDate { get; set; } = DateTime.UtcNow;
    
    public bool IsActive { get; set; } = true;
    
    // Foreign keys
    public int RouteId { get; set; }
    public Route Route { get; set; } = null!;
    
    public int FromStageId { get; set; }
    public Stage FromStage { get; set; } = null!;
    
    public int ToStageId { get; set; }
    public Stage ToStage { get; set; } = null!;
}
