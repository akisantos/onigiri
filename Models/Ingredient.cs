using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace onigiri.Models;

public class Ingredient
{
    public Guid Id { get; set; }
    
    [Required, MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    public string[] AlternateNames { get; set; } = Array.Empty<string>();
    
    [MaxLength(50)]
    public string DefaultUnit { get; set; } = string.Empty;
    
    public string? ImageUrl { get; set; }
    
    public int DefaultExpiryCool { get; set; }
    public int DefaultExpiryFrozen { get; set; }
    
    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }

}
