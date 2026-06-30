using System.ComponentModel.DataAnnotations;

namespace AG.AutoGest.Api.Models;

public class Certificado
{
    public int Id { get; set; }

    [Required]
    public string Participante { get; set; } = string.Empty;

    [Required]
    public string Evento { get; set; } = string.Empty;

    [Required]
    public string Descricao { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
