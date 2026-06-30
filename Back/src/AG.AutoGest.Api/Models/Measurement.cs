using System.ComponentModel.DataAnnotations;

namespace AG.AutoGest.Api.Models;

public class Measurement
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public double Value { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
