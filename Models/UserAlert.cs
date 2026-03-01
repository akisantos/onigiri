using System.ComponentModel.DataAnnotations;

namespace onigiri.Models;

public class UserAlert
{
    public Guid Id { get; set; }
    
    public Guid UserId { get; set; }
    public AppUser? User { get; set; }
    
    [Required, MaxLength(50)]
    public string Type { get; set; } = string.Empty; // "ExpirySoon", "LowStock"
    
    public DateTime TriggeredAt { get; set; }
    public bool Dismissed { get; set; } = false;
}