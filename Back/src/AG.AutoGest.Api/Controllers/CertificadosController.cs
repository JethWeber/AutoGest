using AG.AutoGest.Api.Data;
using AG.AutoGest.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AG.AutoGest.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CertificadosController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;

    public CertificadosController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Certificado>>> GetAll()
    {
        var certificados = await _dbContext.Certificados.OrderByDescending(c => c.CreatedAt).ToListAsync();
        return Ok(certificados);
    }

    [HttpPost]
    public async Task<ActionResult<Certificado>> Create(Certificado certificado)
    {
        _dbContext.Certificados.Add(certificado);
        await _dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(Create), new { id = certificado.Id }, certificado);
    }
}
