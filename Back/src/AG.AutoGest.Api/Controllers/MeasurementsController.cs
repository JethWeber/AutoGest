using AG.AutoGest.Api.Data;
using AG.AutoGest.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AG.AutoGest.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MeasurementsController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;

    public MeasurementsController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Measurement>>> GetAll()
    {
        var measurements = await _dbContext.Measurements.OrderByDescending(m => m.CreatedAt).ToListAsync();
        return Ok(measurements);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Measurement>> GetById(int id)
    {
        var measurement = await _dbContext.Measurements.FindAsync(id);
        if (measurement is null)
        {
            return NotFound();
        }

        return Ok(measurement);
    }

    [HttpPost]
    public async Task<ActionResult<Measurement>> Create(Measurement measurement)
    {
        _dbContext.Measurements.Add(measurement);
        await _dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = measurement.Id }, measurement);
    }
}
