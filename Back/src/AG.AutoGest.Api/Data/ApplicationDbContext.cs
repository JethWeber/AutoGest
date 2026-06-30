using AG.AutoGest.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AG.AutoGest.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Measurement> Measurements => Set<Measurement>();
    public DbSet<Certificado> Certificados => Set<Certificado>();
    public DbSet<Contrato> Contratos => Set<Contrato>();
    public DbSet<ContratoEstagio> ContratosEstagio => Set<ContratoEstagio>();
    public DbSet<User> Users => Set<User>();
}
