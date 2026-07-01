using AG.AutoGest.Api.Models;

namespace AG.AutoGest.Api.Services.Interfaces;

public interface ICertificadoService
{
    Task<IEnumerable<Certificado>> GetAllAsync();
    Task<Certificado?> GetByIdAsync(int id);
    Task<Certificado> CreateAsync(Certificado certificado);
    Task<IEnumerable<Certificado>> CreateBatchAsync(IEnumerable<Certificado> certificados);
}
