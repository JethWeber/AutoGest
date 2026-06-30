using System.ComponentModel.DataAnnotations;

namespace AG.AutoGest.Api.Models;

public class Contrato
{
    public int Id { get; set; }

    [Required]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    public string Descricao { get; set; } = string.Empty;

    [Required]
    public string NomeCliente { get; set; } = string.Empty;

    public decimal Valor { get; set; }

    [Required]
    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
