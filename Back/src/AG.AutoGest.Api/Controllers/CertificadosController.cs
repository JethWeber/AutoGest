using AG.AutoGest.Api.Models;
using AG.AutoGest.Api.Services.Documents.Interfaces;
using AG.AutoGest.Api.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AG.AutoGest.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CertificadosController : ControllerBase
{
    private readonly ICertificadoService _certificadoService;
    private readonly ICertificadoPdfGenerator _pdfGenerator;

    public CertificadosController(
        ICertificadoService certificadoService,
        ICertificadoPdfGenerator pdfGenerator)
    {
        _certificadoService = certificadoService;
        _pdfGenerator = pdfGenerator;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Certificado>))]
    public async Task<ActionResult<IEnumerable<Certificado>>> GetAll()
    {
        return Ok(await _certificadoService.GetAllAsync());
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Certificado))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Certificado>> GetById(int id)
    {
        var certificado = await _certificadoService.GetByIdAsync(id);
        return certificado is null ? NotFound() : Ok(certificado);
    }

    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Certificado))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Certificado>> Create([FromBody] Certificado certificado)
    {
        var criado = await _certificadoService.CreateAsync(certificado);
        return CreatedAtAction(nameof(GetById), new { id = criado.Id }, criado);
    }

    [HttpPost("lote")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Certificado>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<Certificado>>> CreateBatch([FromBody] IEnumerable<Certificado> certificados)
    {
        var criados = await _certificadoService.CreateBatchAsync(certificados);
        return Ok(criados);
    }

    [HttpGet("{id}/pdf")]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FileResult))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPdf(int id)
    {
        var certificado = await _certificadoService.GetByIdAsync(id);
        if (certificado is null)
        {
            return NotFound();
        }

        var pdfBytes = _pdfGenerator.Gerar(certificado);
        var fileName = $"certificado_{certificado.Participante.Replace(' ', '_')}.pdf";

        return File(pdfBytes, "application/pdf", fileName);
    }
}
