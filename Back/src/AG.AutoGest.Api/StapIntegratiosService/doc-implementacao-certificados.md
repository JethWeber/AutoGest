# Doc de Implementação — Certificados

Parte 1 de N. Cobre apenas o módulo de **Certificados**: Service de negócio + geração do PDF a partir do template enviado.

Stack assumida: **QuestPDF** (nativo .NET, sem dependências externas no container). Se quiseres mudar para HTML→PDF, esta parte de geração é a única que muda — o Service e o Controller mantêm-se iguais.

---

## 1. Objetivo

- Extrair a lógica de `CertificadosController` para um `CertificadoService` (CRUD + regras).
- Criar um gerador de PDF que recebe um `Certificado` e devolve um `byte[]` pronto a descarregar, usando o template visual (`certificado_model.jpeg`) como base.
- Expor dois endpoints novos: gerar PDF individual e gerar em lote.

---

## 2. Pacote NuGet a adicionar

No `AG_AutoGest_Api.csproj`:

```xml
<ItemGroup>
  <PackageReference Include="QuestPDF" Version="2024.10.*" />
</ItemGroup>
```

No arranque da aplicação (`Program.cs`), o QuestPDF exige a licença (Community é grátis até certo nº de utilizadores/ano — confirma o teu caso de uso, mas para uso interno de uma empresa pequena normalmente serve):

```csharp
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
```

---

## 3. Estrutura de ficheiros a criar

```
AG.AutoGest.Api/
├── Services/
│   ├── Interfaces/
│   │   └── ICertificadoService.cs
│   └── CertificadoService.cs
├── Services/Documents/
│   ├── Interfaces/
│   │   └── ICertificadoPdfGenerator.cs
│   └── CertificadoPdfGenerator.cs
└── Assets/
    └── Templates/
        └── certificado_base.jpeg   <- cópia do template enviado
```

A imagem do template (a que mandaste) entra como **Conteúdo** no projeto, para ser copiada para o output do build:

```xml
<ItemGroup>
  <Content Include="Assets\Templates\certificado_base.jpeg">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </Content>
</ItemGroup>
```

---

## 4. Mapeamento Model → Template

O template tem 4 zonas de texto dinâmico, mapeadas para os campos atuais de `Certificado`:

| Zona no template | Campo do Model | Observação |
|---|---|---|
| "Claudia Reyes" (nome em script) | `Participante` | Texto grande, fonte cursiva |
| "POR CONCLUIR... CURSO DE CAPACITAÇÃO DE ..." | `Evento` + `Descricao` | A frase fixa fica no template; só a parte final (nome do curso) é dinâmica |
| Data (não existe no template atual, mas é comum existir) | `CreatedAt` | A confirmar se entra no layout final |
| Assinaturas | — | Estáticas, sem dado dinâmico por agora |

> Nota: o `Descricao` no model atual é livre (string única). Vou usá-lo como o texto completo a seguir a "por concluir satisfatoriamente...". Se quiseres separar "tipo de curso" de "nome do curso" como campos distintos, isso implica alterar o `Certificado` model — diz se queres já incluir isso aqui ou deixamos para depois.

---

## 5. Service de negócio

### `Services/Interfaces/ICertificadoService.cs`

```csharp
using AG.AutoGest.Api.Models;

namespace AG.AutoGest.Api.Services.Interfaces;

public interface ICertificadoService
{
    Task<IEnumerable<Certificado>> GetAllAsync();
    Task<Certificado?> GetByIdAsync(int id);
    Task<Certificado> CreateAsync(Certificado certificado);
    Task<IEnumerable<Certificado>> CreateBatchAsync(IEnumerable<Certificado> certificados);
}
```

### `Services/CertificadoService.cs`

```csharp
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
```

> Nota: `GetByIdAsync` é novo — não existia no Controller original (só havia `GetAll` e `Create`). Vai ser necessário para o endpoint de PDF individual buscar o certificado certo.

---

## 6. Gerador de PDF

### `Services/Documents/Interfaces/ICertificadoPdfGenerator.cs`

```csharp
using AG.AutoGest.Api.Models;

namespace AG.AutoGest.Api.Services.Documents.Interfaces;

public interface ICertificadoPdfGenerator
{
    byte[] Gerar(Certificado certificado);
}
```

### `Services/Documents/CertificadoPdfGenerator.cs`

```csharp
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
        var imagemTemplate = File.ReadAllBytes(_templatePath);

        var documento = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(0);

                page.Content().Layers(layers =>
                {
                    // Camada 1: imagem de fundo (template fixo)
                    layers.Layer().Image(imagemTemplate).FitArea();

                    // Camada 2: textos dinâmicos sobrepostos
                    layers.PrimaryLayer()
                        .Padding(40)
                        .Column(col =>
                        {
                            // Espaço até à zona do nome (ajustar % depois de calibrar visualmente)
                            col.Item().Height(220);

                            col.Item().AlignCenter().Text(certificado.Participante)
                                .FontSize(40)
                                .Italic()
                                .FontColor(Colors.Green.Darken3);

                            col.Item().Height(20);

                            col.Item().AlignCenter().Text(text =>
                            {
                                text.Span("POR CONCLUIR SATISFATORIAMENTE O CURSO DE CAPACITAÇÃO DE \"")
                                    .FontSize(12);
                                text.Span(certificado.Evento).FontSize(12).SemiBold();
                                text.Span("\" — " + certificado.Descricao).FontSize(12);
                            });
                        });
                });
            });
        });

        return documento.GeneratePdf();
    }
}
```

> **Importante — calibração pendente**: as posições (`Height(220)`, `FontSize(40)`, cor verde) foram estimadas a olho a partir da imagem que mandaste. Vai precisar de um ajuste fino depois de gerar o primeiro PDF de teste e comparar lado a lado com o template — isto é normal neste tipo de overlay, não é possível acertar 100% sem testar.

---

## 7. Registo no `Program.cs`

```csharp
builder.Services.AddScoped<ICertificadoService, CertificadoService>();
builder.Services.AddScoped<ICertificadoPdfGenerator, CertificadoPdfGenerator>();

// antes do app.Run():
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
```

---

## 8. Controller atualizado

```csharp
using AG.AutoGest.Api.Models;
using AG.AutoGest.Api.Services.Interfaces;
using AG.AutoGest.Api.Services.Documents.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AG.AutoGest.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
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
    public async Task<ActionResult<IEnumerable<Certificado>>> GetAll()
    {
        return Ok(await _certificadoService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Certificado>> GetById(int id)
    {
        var certificado = await _certificadoService.GetByIdAsync(id);
        return certificado is null ? NotFound() : Ok(certificado);
    }

    [HttpPost]
    public async Task<ActionResult<Certificado>> Create(Certificado certificado)
    {
        var criado = await _certificadoService.CreateAsync(certificado);
        return CreatedAtAction(nameof(GetById), new { id = criado.Id }, criado);
    }

    [HttpPost("lote")]
    public async Task<ActionResult<IEnumerable<Certificado>>> CreateBatch(IEnumerable<Certificado> certificados)
    {
        var criados = await _certificadoService.CreateBatchAsync(certificados);
        return Ok(criados);
    }

    [HttpGet("{id}/pdf")]
    public async Task<IActionResult> GetPdf(int id)
    {
        var certificado = await _certificadoService.GetByIdAsync(id);
        if (certificado is null) return NotFound();

        var pdfBytes = _pdfGenerator.Gerar(certificado);
        var fileName = $"certificado_{certificado.Participante.Replace(" ", "_")}.pdf";

        return File(pdfBytes, "application/pdf", fileName);
    }
}
```

Endpoints finais deste módulo:

| Método | Rota | Função |
|---|---|---|
| GET | `/api/certificados` | listar todos |
| GET | `/api/certificados/{id}` | obter um |
| POST | `/api/certificados` | criar um |
| POST | `/api/certificados/lote` | criar vários (mesmo evento, participantes diferentes) |
| GET | `/api/certificados/{id}/pdf` | gerar e descarregar o PDF |

---

## 9. Teste manual

```bash
# criar certificado
curl -X POST http://localhost:5001/api/certificados \
  -H "Content-Type: application/json" \
  -d '{"participante":"Claudia Reyes","evento":"Primeiros Auxílios e Atenção em Desastres","descricao":"Carga horária de 20 horas"}'

# descarregar PDF (substituir {id} pelo id devolvido acima)
curl http://localhost:5001/api/certificados/1/pdf --output certificado.pdf
```

Abrir `certificado.pdf` e comparar visualmente com `certificado_model.jpeg` — é aqui que se ajustam as coordenadas/fonte do passo 6.

---

## 10. Em aberto para esta parte

1. Confirmar se ficas com QuestPDF ou preferes HTML→PDF.
2. Calibrar visualmente as posições do nome e do texto no PDF gerado (passo 6).
3. Decidir se `Descricao` deve passar a ser dois campos separados (tipo de curso vs. carga horária, p. ex.) para dar mais controlo ao layout.
4. Avaliar se precisas de assinatura digital/imagem nas linhas "FIRMA" (atualmente o template já as tem desenhadas, fixas).

Quando confirmares, sigo para a Parte 2 (Contratos) e Parte 3 (Relatórios).
