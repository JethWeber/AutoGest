using AG.AutoGest.Api.Models;
using AG.AutoGest.Api.Services.Documents.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AG.AutoGest.Api.Services.Documents;

public class CertificadoPdfGenerator : ICertificadoPdfGenerator
{
    private readonly string _templatePath;

    public CertificadoPdfGenerator(IWebHostEnvironment env)
    {
        _templatePath = Path.Combine(env.ContentRootPath, "Assets", "Templates", "certificado_base.jpeg");
    }

    public byte[] Gerar(Certificado certificado)
    {
        if (!File.Exists(_templatePath))
        {
            throw new FileNotFoundException("O template do certificado não foi encontrado.", _templatePath);
        }

        var imagemTemplate = File.ReadAllBytes(_templatePath);

        var documento = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(0);

                page.Content().Layers(layers =>
                {
                    layers.Layer().Image(imagemTemplate).FitArea();

                    layers.PrimaryLayer().Padding(40).Column(col =>
                    {
                        col.Item().Height(220);

                        col.Item().AlignCenter().Text(certificado.Participante)
                            .FontSize(40)
                            .Italic()
                            .FontColor(Colors.Black);

                        col.Item().Height(20);

                        col.Item().AlignCenter().Text(text =>
                        {
                            text.Span("POR CONCLUIR SATISFATORIAMENTE O CURSO DE CAPACITAÇÃO DE \"")
                                .FontSize(12);
                            text.Span(certificado.Evento)
                                .FontSize(12)
                                .SemiBold();
                            text.Span("\" — " + certificado.Descricao)
                                .FontSize(12);
                        });
                    });
                });
            });
        });

        return documento.GeneratePdf();
    }
}
