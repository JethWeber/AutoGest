using AG.AutoGest.Api.Models;

namespace AG.AutoGest.Api.Services.Documents.Interfaces;

public interface ICertificadoPdfGenerator
{
    byte[] Gerar(Certificado certificado);
}
