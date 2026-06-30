using AG.AutoGest.Api.Data;
using AG.AutoGest.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AG.AutoGest.Api.Controllers;

[ApiController]
[Route("api/contratos")]
public class ContratosController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;

    public ContratosController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Contrato>>> GetAll()
    {
        var contratos = await _dbContext.Contratos.OrderByDescending(c => c.CreatedAt).ToListAsync();
        return Ok(contratos);
    }

    [HttpPost]
    public async Task<ActionResult<Contrato>> Create(Contrato contrato)
    {
        _dbContext.Contratos.Add(contrato);
        await _dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = contrato.Id }, contrato);
    }
}
