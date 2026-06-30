---
title: "Documentação Técnica da API"
subtitle: "AG AutoGest — Backend .NET Core para o Sistema Integrado de Automação de Processos"
author: "Especificação de Backend — Web API (.NET 8 + EF Core + SQLite)"
date: "Versão 1.0 — Junho de 2026"
lang: pt
---

\newpage

# 1. Introdução

## 1.1 Objetivo do Documento

Este documento especifica, de forma completa e detalhada, a **Web API em .NET Core** que deverá ser construída para servir o frontend **AG AutoGest** (aplicação Vue 3 já desenvolvida e fornecida como referência). O objetivo é que qualquer desenvolvedor .NET consiga implementar o backend sem ambiguidades, a partir:

- da modelagem de dados (entidades e relacionamentos);
- da lista completa de *endpoints* REST, com rotas, métodos HTTP, corpos de requisição/resposta e códigos de status;
- das regras de negócio observadas diretamente no código-fonte do frontend (campos de formulário, fluxos de tela e chamadas `axios`/`fetch` já existentes);
- da configuração de infraestrutura (CORS, base de dados, autenticação, geração de documentos).

## 1.2 Visão Geral do Sistema

**AG AutoGest** é um sistema interno de automação de processos administrativos de uma empresa de consultoria (E. Empreende Comércio e Prestação de Serviços, Lda. — Luanda, Angola). O sistema permite:

1. **Autenticação** de colaboradores no sistema.
2. **Dashboard** com indicadores operacionais, financeiros e um gráfico de rendimento.
3. **Contratos Comerciais** (clientes) — geração automática de contratos de prestação de serviços.
4. **Contratos de Estágio** (RH) — geração automática de contratos de estágio não remunerado.
5. **Relatórios** mensais por departamento (Operações, Comercial, TI, RH).
6. **Certificados** de participação — emissão individual e em lote (upload de Excel/CSV).
7. Tela de sucesso com lista de documentos gerados para *download* (PDF/DOCX/ZIP).

O frontend já está implementado em **Vue 3 + Axios + Chart.js + Tailwind**, e algumas chamadas já apontam para uma API esperada em:

```
const API_URL = 'http://localhost:5001/api';
```

Este documento define **exatamente** o que essa API deve responder em cada rota, e expande essa base para cobrir 100% das telas existentes no frontend (Dashboard, Contratos Comerciais, Contratos de Estágio, Relatórios e Certificados), já que no código-fonte fornecido apenas os módulos de **Certificados** e **Contratos de Estágio** estavam parcialmente ligados à API.

## 1.3 Stack Tecnológica Proposta

| Camada | Tecnologia |
|---|---|
| Framework Web API | **ASP.NET Core 8 (.NET 8 LTS)** |
| ORM | **Entity Framework Core 8** |
| Base de Dados | **SQLite** (arquivo local `autogest.db`) |
| Autenticação | **JWT Bearer Token** |
| Documentação interativa | **Swashbuckle (Swagger / OpenAPI)** |
| Geração de PDF | **QuestPDF** (licença gratuita para pequenas empresas) |
| Geração de DOCX | **DocumentFormat.OpenXml** |
| Leitura de Excel/CSV (lote de certificados) | **ClosedXML** / **CsvHelper** |
| Validação de DTOs | **FluentValidation** |
| Logging | **Serilog** (opcional, recomendado) |
| Mapeamento de objetos | **AutoMapper** (opcional) |

> **Nota:** o frontend já importa `axios`, portanto a API deve responder sempre em **JSON** (`application/json`) e habilitar **CORS** para a origem onde o frontend Vue for servido.

\newpage

# 2. Arquitetura da Solução

## 2.1 Visão Geral

```
┌────────────────────────┐        HTTPS/JSON        ┌──────────────────────────────┐
│   Frontend (Vue 3)     │  ───────────────────────▶ │   AG.AutoGest.Api (.NET 8)   │
│  index.html + Axios    │ ◀───────────────────────  │   ASP.NET Core Web API       │
└────────────────────────┘                            └───────────────┬──────────────┘
                                                                       │ EF Core
                                                                       ▼
                                                        ┌──────────────────────────────┐
                                                        │      SQLite (autogest.db)    │
                                                        └──────────────────────────────┘
```

## 2.2 Estrutura de Pastas Recomendada (Projeto .NET)

```
AG.AutoGest.Api/
│
├── Controllers/
│   ├── AuthController.cs
│   ├── DashboardController.cs
│   ├── ContratosComerciaisController.cs
│   ├── ContratosEstagioController.cs
│   ├── CertificadosController.cs
│   ├── RelatoriosController.cs
│   └── DocumentosController.cs
│
├── Models/                      (Entidades EF Core)
│   ├── Usuario.cs
│   ├── ContratoComercial.cs
│   ├── ContratoEstagio.cs
│   ├── Certificado.cs
│   ├── Relatorio.cs
│   ├── InsightDashboard.cs
│   └── DocumentoGerado.cs
│
├── DTOs/
│   ├── Auth/
│   ├── Contratos/
│   ├── Certificados/
│   ├── Relatorios/
│   └── Dashboard/
│
├── Data/
│   ├── AutoGestDbContext.cs
│   └── Seed/DbSeeder.cs
│
├── Services/
│   ├── IPdfGeneratorService.cs / PdfGeneratorService.cs
│   ├── IDocxGeneratorService.cs / DocxGeneratorService.cs
│   ├── ICertificadoLoteService.cs / CertificadoLoteService.cs
│   ├── ITokenService.cs / TokenService.cs
│   └── IDashboardService.cs / DashboardService.cs
│
├── Repositories/  (opcional, padrão Repository genérico)
│   └── IRepository.cs / Repository.cs
│
├── Middlewares/
│   └── ExceptionHandlingMiddleware.cs
│
├── appsettings.json
├── appsettings.Development.json
└── Program.cs
```

## 2.3 Padrão Arquitetural

Recomenda-se uma arquitetura em camadas simplificada (sem necessidade de Clean Architecture completa, dado o porte do projeto):

- **Controllers** → recebem a requisição HTTP, validam o DTO de entrada e delegam para os **Services**.
- **Services** → contêm a lógica de negócio (ex.: gerar PDF do contrato, processar lote de certificados, calcular indicadores do dashboard).
- **Data (DbContext)** → acesso a dados via EF Core, injetado nos *Services* ou diretamente nos *Controllers* para operações simples de CRUD.
- **DTOs** → nunca expor as entidades EF Core diretamente nas respostas da API (evita *over-posting* e vazamento de campos internos).

\newpage

# 3. Configuração do Projeto

## 3.1 Pacotes NuGet

```bash
dotnet new webapi -n AG.AutoGest.Api
cd AG.AutoGest.Api

dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Swashbuckle.AspNetCore
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package QuestPDF
dotnet add package DocumentFormat.OpenXml
dotnet add package ClosedXML
dotnet add package FluentValidation.AspNetCore
dotnet add package BCrypt.Net-Next
```

## 3.2 `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=autogest.db"
  },
  "Jwt": {
    "Key": "CHAVE-SECRETA-DE-NO-MINIMO-32-CARACTERES-AQUI",
    "Issuer": "AG.AutoGest.Api",
    "Audience": "AG.AutoGest.Frontend",
    "ExpiracaoMinutos": 480
  },
  "Cors": {
    "OrigensPermitidas": [ "http://localhost:5173", "http://127.0.0.1:5500", "http://localhost:5500" ]
  },
  "ArmazenamentoArquivos": {
    "PastaDocumentosGerados": "DocumentosGerados"
  },
  "Logging": {
    "LogLevel": { "Default": "Information", "Microsoft.AspNetCore": "Warning" }
  },
  "AllowedHosts": "*"
}
```

## 3.3 `Program.cs` (esqueleto completo)

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using AG.AutoGest.Api.Data;
using AG.AutoGest.Api.Services;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// QuestPDF licença comunitária (gratuita)
QuestPDF.Settings.License = LicenseType.Community;

// 1. DbContext (SQLite)
builder.Services.AddDbContext<AutoGestDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. CORS — liberar para o frontend Vue
var origensPermitidas = builder.Configuration.GetSection("Cors:OrigensPermitidas").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("PoliticaFrontend", policy =>
        policy.WithOrigins(origensPermitidas)
              .AllowAnyHeader()
              .AllowAnyMethod());
    // Durante o desenvolvimento local (arquivo HTML aberto diretamente), usar:
    options.AddPolicy("DesenvolvimentoLivre", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// 3. Autenticação JWT
var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

// 4. Serviços de aplicação (DI)
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IPdfGeneratorService, PdfGeneratorService>();
builder.Services.AddScoped<IDocxGeneratorService, DocxGeneratorService>();
builder.Services.AddScoped<ICertificadoLoteService, CertificadoLoteService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// 5. Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Aplica migrações automaticamente no arranque (ambiente de desenvolvimento)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AutoGestDbContext>();
    db.Database.Migrate();
    DbSeeder.Popular(db); // dados iniciais (usuário admin, etc.)
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("DesenvolvimentoLivre");
}
else
{
    app.UseCors("PoliticaFrontend");
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

> **Importante (CORS):** como o `index.html` do frontend pode ser aberto diretamente como arquivo local ou servido por um *live server* em porta diferente da API (`5001`), a API **deve** habilitar CORS. Em produção, restringir `OrigensPermitidas` ao domínio real do frontend.

> **Porta da API:** o frontend já está fixado para `http://localhost:5001/api`. Configurar isso em `Properties/launchSettings.json` (`applicationUrl`) ou via `app.Urls.Add("http://localhost:5001")` em `Program.cs`.

bash
cat >> /home/claude/api_doc/doc.md << 'MDEOF'

\newpage

# 4. Modelo de Dados (Entidades EF Core)

## 4.1 Diagrama Entidade-Relacionamento (visão lógica)

```
Usuario (1) ─── login ──▶ (gera) Token JWT

ContratoComercial  ──┐
ContratoEstagio     ──┼──▶ DocumentoGerado (1:N) ──▶ arquivo físico (PDF/DOCX)
Certificado          ──┤
Relatorio            ──┘

InsightDashboard  (tabela de apoio, indicadores editáveis do painel)
```

Cada um dos quatro módulos de negócio (Contrato Comercial, Contrato de Estágio, Certificado, Relatório) é uma entidade própria. Sempre que um documento é gerado (PDF/DOCX), cria-se um registo em **DocumentoGerado**, referenciando o tipo e o Id de origem — isso alimenta a tela de "Processamento Concluído" do frontend (lista de arquivos para download).

## 4.2 `Usuario`

| Campo | Tipo | Observações |
|---|---|---|
| Id | int (PK, identity) | |
| Nome | string(150) | |
| Email | string(150) | único, usado no login |
| SenhaHash | string | hash via BCrypt, nunca texto puro |
| Cargo | string(80) | ex.: "Colaborador AG" |
| Ativo | bool | default `true` |
| CriadoEm | DateTime | default `UtcNow` |

```csharp
public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public string Cargo { get; set; } = "Colaborador AG";
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
```

## 4.3 `ContratoComercial` (corresponde ao formulário "Contratos Comerciais (Clientes)")

Campos extraídos diretamente do objeto `comercial` do Vue (`comercial.empresa`, `comercial.nif`, etc.):

| Campo | Tipo | Origem no frontend |
|---|---|---|
| Id | int (PK) | — |
| Empresa | string(200) | `comercial.empresa` |
| Nif | string(20) | `comercial.nif` |
| Representante | string(150) | `comercial.representante` |
| Servico | string(250) | `comercial.servico` |
| Valor | decimal(18,2) | `comercial.valor` (mensal, em AOA) |
| Vigencia | string(50) | `comercial.vigencia` (ex.: "12 Meses") |
| Observacoes | string(1000)? | `comercial.observacoes` |
| Status | string(30) | "Ativo" / "Encerrado" / "Pendente" |
| DataCriacao | DateTime | default `UtcNow` |
| CaminhoArquivoPdf | string? | preenchido após emissão do contrato |

```csharp
public class ContratoComercial
{
    public int Id { get; set; }
    public string Empresa { get; set; } = string.Empty;
    public string Nif { get; set; } = string.Empty;
    public string Representante { get; set; } = string.Empty;
    public string Servico { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string Vigencia { get; set; } = string.Empty;
    public string? Observacoes { get; set; }
    public string Status { get; set; } = "Ativo";
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public string? CaminhoArquivoPdf { get; set; }
}
```

## 4.4 `ContratoEstagio` (corresponde ao formulário "Contratos de Estágio (RH)")

Campos extraídos do objeto `estagio` do Vue:

| Campo | Tipo | Origem no frontend |
|---|---|---|
| Id | int (PK) | — |
| Nome | string(150) | `estagio.nome` |
| Idade | int | `estagio.idade` |
| Bi | string(30) | `estagio.bi` (Bilhete de Identidade) |
| Naturalidade | string(100) | `estagio.naturalidade` |
| Morada | string(250) | `estagio.morada` |
| Curso | string(250) | `estagio.curso` |
| Instituicao | string(200) | `estagio.instituicao` |
| Departamento | string(100) | `estagio.departamento` (enum sugerido abaixo) |
| CargaSemanal | string(30) | `estagio.carga` (ex.: "20 horas") |
| Regime | string(20) | `estagio.regime` → `Presencial` \| `Híbrido` \| `Remoto` |
| Kpi | string(300) | `estagio.kpi` |
| OfereceTransporte | bool | `estagio.ofereceTransporte` |
| Status | string(30) | "Ativo" / "Concluído" / "Rescindido" |
| DataCriacao | DateTime | default `UtcNow` |
| CaminhoArquivoPdf | string? | preenchido após emissão |

**Valores sugeridos para `Departamento`** (vistos no `<select>` do frontend): `Tecnologia da Informação (TI)`, `Contabilidade e Finanças`, `Marketing Digital & Vendas`, `Operações e Gestão de Projetos`.

```csharp
public class ContratoEstagio
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }
    public string Bi { get; set; } = string.Empty;
    public string Naturalidade { get; set; } = string.Empty;
    public string Morada { get; set; } = string.Empty;
    public string Curso { get; set; } = string.Empty;
    public string Instituicao { get; set; } = string.Empty;
    public string Departamento { get; set; } = string.Empty;
    public string CargaSemanal { get; set; } = "20 horas";
    public string Regime { get; set; } = "Híbrido";
    public string Kpi { get; set; } = string.Empty;
    public bool OfereceTransporte { get; set; }
    public string Status { get; set; } = "Ativo";
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public string? CaminhoArquivoPdf { get; set; }
}
```

## 4.5 `Certificado`

Campos extraídos do objeto `certificado` do Vue (já consumido por `axios.post('/certificados', ...)` no frontend):

| Campo | Tipo | Origem no frontend |
|---|---|---|
| Id | int (PK) | — |
| Participante | string(150) | `certificado.participante` |
| Evento | string(250) | `certificado.evento` |
| Descricao | string(500) | `certificado.descricao` |
| CodigoValidacao | Guid | gerado pela API (código único impresso no certificado) |
| DataEmissao | DateTime | default `UtcNow` |
| CaminhoArquivoPdf | string? | preenchido após emissão |
| OrigemLote | bool | `true` se criado via upload de Excel/CSV |

```csharp
public class Certificado
{
    public int Id { get; set; }
    public string Participante { get; set; } = string.Empty;
    public string Evento { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public Guid CodigoValidacao { get; set; } = Guid.NewGuid();
    public DateTime DataEmissao { get; set; } = DateTime.UtcNow;
    public string? CaminhoArquivoPdf { get; set; }
    public bool OrigemLote { get; set; } = false;
}
```

## 4.6 `Relatorio`

Modelo único (tabela simples) que acomoda os quatro "modelos" de relatório vistos no frontend (`Operações`, `Comercial`, `Tecnologia (TI)`, `Recursos Humanos`), usando colunas específicas anuláveis — abordagem mais simples para SQLite do que *Table-per-Hierarchy*:

| Campo | Tipo | Observações |
|---|---|---|
| Id | int (PK) | — |
| Modelo | string(20) | `Operacoes` \| `Comercial` \| `TI` \| `RH` |
| Mes | string(20) | ex.: `"Maio / 2026"` — `relatorio.mes` |
| Rendimento | int | `relatorio.rendimento` (0–100, %) |
| Projetos | int? | usado quando `Modelo = Operacoes` → `relatorio.operacoes.projetos` |
| EficienciaOperacional | decimal? | `relatorio.operacoes.eficiencia` |
| NovosContratos | int? | usado quando `Modelo = Comercial` → `relatorio.comercial.novosContratos` |
| TaxaConversao | decimal? | `relatorio.comercial.conversao` |
| ModulosAutomatizados | int? | usado quando `Modelo = TI` → `relatorio.ti.modulos` |
| Uptime | decimal? | `relatorio.ti.uptime` |
| AvaliacoesPdi | int? | usado quando `Modelo = RH` → `relatorio.rh.pdis` |
| TaxaRetencao | decimal? | `relatorio.rh.retencao` |
| DataCriacao | DateTime | default `UtcNow` |
| CaminhoArquivoPdf | string? | |
| CaminhoArquivoDocx | string? | (frontend exibe `Relatorio_Mensal.docx` na tela de sucesso) |

> ⚠️ **Atenção a uma inconsistência no código do frontend:** o objeto inicial `relatorio.ti` é populado com a chave `modelos` (`ti: { modelos: 3, uptime: 99.8 }`), mas o `<input>` correspondente usa `v-model="relatorio.ti.modulos"` (chave **modulos**, sem o "e"). Recomenda-se que a equipa de frontend corrija para `modulos` antes da integração; a API, em todo caso, deve expor o campo como **`ModulosAutomatizados`** (nome semanticamente correto), e o DTO de request deve aceitar a chave `modulos`.

```csharp
public class Relatorio
{
    public int Id { get; set; }
    public string Modelo { get; set; } = "Operacoes"; // Operacoes | Comercial | TI | RH
    public string Mes { get; set; } = string.Empty;
    public int Rendimento { get; set; }

    // Operações
    public int? Projetos { get; set; }
    public decimal? EficienciaOperacional { get; set; }

    // Comercial
    public int? NovosContratos { get; set; }
    public decimal? TaxaConversao { get; set; }

    // TI
    public int? ModulosAutomatizados { get; set; }
    public decimal? Uptime { get; set; }

    // RH
    public int? AvaliacoesPdi { get; set; }
    public decimal? TaxaRetencao { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public string? CaminhoArquivoPdf { get; set; }
    public string? CaminhoArquivoDocx { get; set; }
}
```

## 4.7 `InsightDashboard`

Suporta os três cartões superiores do Dashboard ("Calendário Fiscal AGT", "Rácio de Custos Fixos", "Concentração de Receita"), que no frontend atual estão fixos (*hardcoded*) — tornam-se editáveis via API:

```csharp
public class InsightDashboard
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;      // "Calendário Fiscal AGT"
    public string Subtitulo { get; set; } = string.Empty;    // "Imposto de Selo & Retenções"
    public string Mensagem { get; set; } = string.Empty;     // "Alerta Crítico: Todo dia 25"
    public string Tipo { get; set; } = "info";                // info | alerta | critico
    public string IconeFontAwesome { get; set; } = string.Empty; // "fas fa-calendar-alt"
    public string CorBorda { get; set; } = "#3399FF";
}
```

## 4.8 `DocumentoGerado`

Tabela central que alimenta a tela "Processamento Concluído!" (lista de arquivos para download) e o histórico de documentos:

```csharp
public class DocumentoGerado
{
    public int Id { get; set; }
    public TipoDocumentoOrigem TipoOrigem { get; set; }  // enum abaixo
    public int ReferenciaId { get; set; }                // Id do Contrato/Certificado/Relatório
    public string NomeArquivo { get; set; } = string.Empty;   // "Contrato_Assinado.pdf"
    public string CaminhoFisico { get; set; } = string.Empty; // caminho em disco
    public string IconeFontAwesome { get; set; } = "far fa-file-pdf text-red-400";
    public DateTime DataGeracao { get; set; } = DateTime.UtcNow;
}

public enum TipoDocumentoOrigem
{
    ContratoComercial,
    ContratoEstagio,
    Certificado,
    Relatorio
}
```

## 4.9 `AutoGestDbContext`

```csharp
public class AutoGestDbContext : DbContext
{
    public AutoGestDbContext(DbContextOptions<AutoGestDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<ContratoComercial> ContratosComerciais => Set<ContratoComercial>();
    public DbSet<ContratoEstagio> ContratosEstagio => Set<ContratoEstagio>();
    public DbSet<Certificado> Certificados => Set<Certificado>();
    public DbSet<Relatorio> Relatorios => Set<Relatorio>();
    public DbSet<InsightDashboard> InsightsDashboard => Set<InsightDashboard>();
    public DbSet<DocumentoGerado> DocumentosGerados => Set<DocumentoGerado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<ContratoComercial>().Property(c => c.Valor).HasPrecision(18, 2);
        modelBuilder.Entity<Relatorio>().Property(r => r.EficienciaOperacional).HasPrecision(5, 2);
        modelBuilder.Entity<Relatorio>().Property(r => r.TaxaConversao).HasPrecision(5, 2);
        modelBuilder.Entity<Relatorio>().Property(r => r.Uptime).HasPrecision(5, 2);
        modelBuilder.Entity<Relatorio>().Property(r => r.TaxaRetencao).HasPrecision(5, 2);
    }
}
```

**Comandos de migração:**
```bash
dotnet ef migrations add InicialAutoGest
dotnet ef database update
```
MDEOF
echo done
Concluído
