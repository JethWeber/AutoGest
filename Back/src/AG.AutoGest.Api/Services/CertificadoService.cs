using AG.AutoGest.Api.Data;
using AG.AutoGest.Api.Models;
using AG.AutoGest.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AG.AutoGest.Api.Services;

public class CertificadoService : ICertificadoService
{
    private readonly ApplicationDbContext _dbContext;

    public CertificadoService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Certificado>> GetAllAsync()
    {
        return await _dbContext.Certificados
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<Certificado?> GetByIdAsync(int id)
    {
        return await _dbContext.Certificados.FindAsync(id);
    }

    public async Task<Certificado> CreateAsync(Certificado certificado)
    {
        _dbContext.Certificados.Add(certificado);
        await _dbContext.SaveChangesAsync();
        return certificado;
    }

    public async Task<IEnumerable<Certificado>> CreateBatchAsync(IEnumerable<Certificado> certificados)
    {
        var lista = certificados.ToList();
        _dbContext.Certificados.AddRange(lista);
        await _dbContext.SaveChangesAsync();
        return lista;
    }
}
