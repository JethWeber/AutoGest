using AG.AutoGest.Api.Data;
using AG.AutoGest.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AG.AutoGest.Api.Controllers;

[ApiController]
[Route("api/contratos/estagio")]
public class ContratosEstagioController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;

    public ContratosEstagioController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContratoEstagio>>> GetAll()
    {
        var contratos = await _dbContext.ContratosEstagio.OrderByDescending(c => c.CreatedAt).ToListAsync();
        return Ok(contratos);
    }

    [HttpPost]
    public async Task<ActionResult<ContratoEstagio>> Create(ContratoEstagio contratoEstagio)
    {
        _dbContext.ContratosEstagio.Add(contratoEstagio);
        await _dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = contratoEstagio.Id }, contratoEstagio);
    }
}
