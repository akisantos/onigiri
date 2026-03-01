using System;
using System.ComponentModel.DataAnnotations;

namespace onigiri.Models;

public class UserInventoryItem
{
    public Guid Id {get;set;}

    [Required]
    public string Name {get;set;} = string.Empty;

    public Guid UserId { get; set; }
    public AppUser? User { get; set; }

    [MaxLength(50)]
    public string? Location { get; set; } 

    public int ExpiryDays {get;set;}

    [MaxLength(500)]
    public string? CustomNote { get; set; }
    public DateTime ComputedExpiry { get; set; }
    public DateTime AddDate {get;set;}
    public bool IsRemoved {get;set;}

    public bool IsConsumed {get;set;}
    public bool IsDeleted {get;set;}

}
