using System.ComponentModel.DataAnnotations;

namespace AG.AutoGest.Api.Models;

public class ContratoEstagio
{
    public int Id { get; set; }

    [Required]
    public string Nome { get; set; } = string.Empty;

    [Range(0, 150)]
    public int Idade { get; set; }

    [Required]
    public string Bi { get; set; } = string.Empty;

    [Required]
    public string Naturalidade { get; set; } = string.Empty;

    [Required]
    public string Morada { get; set; } = string.Empty;

    [Required]
    public string Curso { get; set; } = string.Empty;

    [Required]
    public string Instituicao { get; set; } = string.Empty;

    [Required]
    public string Departamento { get; set; } = string.Empty;

    [Required]
    public string Carga { get; set; } = string.Empty;

    [Required]
    public string Regime { get; set; } = string.Empty;

    [Required]
    public string Kpi { get; set; } = string.Empty;

    public bool OfereceTransporte { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
