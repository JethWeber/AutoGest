# AG AutoGest — Documentação do Projeto

Última atualização: 2026-06-25

## Visão geral

AG AutoGest é uma interface web para gestão e automação de processos empresariais (contratos, relatórios, certificados, dashboards). A interface é implementada em estáticos HTML/CSS/JS e utiliza bibliotecas via CDN (Tailwind, Vue 3, Chart.js, Font Awesome, Axios). O conjunto demonstra um front-end rico preparado para conectar-se a uma Web API (ex.: .NET) e persistir dados em SQLite.

## Objetivo desta documentação

Descrever o que existe no repositório, explicar cada arquivo principal, dependências observáveis, pontos de integração (API / banco), e oferecer instruções básicas de execução e próximos passos recomendados.

## Estrutura do repositório

- Interface/
  - index.HTML — Tela principal do painel (login, dashboard, navegação). Front-end Vue + Chart.js + Tailwind.
  - int/final/
    - Ag.HTML — Versão detalhada do painel com formulários para contratos, relatórios, certificados, integração com API via `axios` e placeholders para SQLite.
    - kil.HTML — Variante ou arquivo auxiliar (preservado no repositório).

> Nota: O repositório atual contém apenas a camada de interface estática. Não há código de backend no diretório do projeto (pelo que foi detectado neste scan); o front-end espera uma Web API em `http://localhost:5001/api` (ver `Ag.HTML`).

## Descrição dos arquivos principais

- `Interface/index.HTML`
  - Página de entrada com hero, fluxo de login fictício e painel interno.
  - Implementa navegação entre views (dashboard, contratos, relatórios, certificados) usando Vue 3 via CDN.
  - Usa `Chart.js` para gráficos e componentes visuais usando Tailwind (CDN).
  - Comportamento: simula login, mostra cards, botões de ação que disparam funções internas (simulações) e renderiza gráfico.

- `Interface/int/final/Ag.HTML`
  - Versão mais completa e detalhada do painel.
  - Inclui formulários com `v-model` para: dados de estágio, contrato comercial, templates de certificado e parâmetros de relatórios.
  - Integrações explícitas: `axios` para chamadas a `API_URL = 'http://localhost:5001/api'` (rota esperada para `certificados` e `contratos/estagio`).
  - Contém lógica para: carregar dados do SQLite via API, enviar POST para salvar registros e renderizar pré-visualizações (A4/contrato/certificado).
  - Contém estilos específicos (fontes, watermark) e templates de contrato já com placeholders e cláusulas.

- `Interface/int/final/kil.HTML`
  - Arquivo presente no diretório final; pode ser variante ou teste. Recomenda-se inspecionar caso contenha conteúdo relevante adicional.

## Bibliotecas e dependências observadas

- Tailwind CSS (via CDN)
- Vue 3 (via CDN)
- Chart.js (via CDN)
- Font Awesome (via CDN)
- Axios (via CDN, usado em `Ag.HTML`)

Observação: todas são referenciadas por CDN nas páginas HTML; não há package.json/gerenciamento de pacotes no repositório atual.

## Integração backend / banco de dados

- `Ag.HTML` aponta para `API_URL = 'http://localhost:5001/api'` e faz chamadas para endpoints:
  - `GET /certificados`
  - `GET /contratos/estagio`
  - `POST /certificados`
  - `POST /contratos/estagio`

- Suposições razoáveis (baseado no front-end):
  - O backend deverá expor uma Web API REST (por exemplo, .NET Core) e usar SQLite como armazenamento conforme comentário no código.
  - Rotas devem retornar/aceitar JSON compatível com os modelos usados pelos formulários (objetos de estágio, contratos, certificados, etc.).

## Como executar localmente (front-end estático)

1. Abrir os arquivos HTML diretamente no navegador (duplo clique) — funciona pois dependências vêm de CDN.
2. Para servir via HTTP (recomendado) execute na raiz do projeto:

```bash
cd /home/weber/projects/autogest/Interface
python3 -m http.server 8000
# ou com node (se preferir): npx http-server -p 8000
```

Abra `http://localhost:8000/index.HTML` no navegador.

## Como configurar o backend (resumo sugestão)

1. Criar uma Web API (preferência: .NET 6/7/8 ou Node/Express) com endpoints listados acima.
2. Implementar persistência SQLite (tabelas: certificados, contratos_estagio, contratos_comerciais, etc.).
3. CORS: habilitar CORS para permitir chamadas do front-end (origem local).
4. Executar API em `http://localhost:5001` para compatibilidade com o front-end.

Exemplo mínimo (apenas orientação):

```bash
# .NET (exemplo conceitual)
dotnet new webapi -o AutoGestApi
cd AutoGestApi
# adicionar package Microsoft.Data.Sqlite ou EF Core SQLite
# implementar endpoints para /certificados e /contratos/estagio
dotnet run --urls http://localhost:5001
```

## Sugestões de melhorias e pontos de atenção

- Separar o CSS/JS em ficheiros estáticos (em vez de inline) para manutenção.
- Adicionar um `README.md` com instruções de desenvolvimento (criei `DOCUMENTATION.md` como referência técnica).
- Versionar dependências e configurar um package manager (npm/yarn) se o projeto crescer.
- Implementar autenticação real (o login é atualmente simulado no front-end).
- Validar e sanitizar entradas antes de enviar ao backend.

## Próximos passos recomendados

1. Implementar o backend (API) e as rotas esperadas; conectar ao SQLite.
2. Criar scripts de seed para popular banco com exemplos.
3. Adicionar testes básicos (unit/integration) para API.
4. Padronizar e minificar assets, criar pipeline de build se necessário.

## Contato / Autoria

Este documento foi gerado automaticamente a partir da inspeção dos arquivos do diretório `Interface/`. Se desejar, posso:

- Gerar um `README.md` mais enxuto para exibição no GitHub.
- Criar templates de API (exemplo .NET) compatíveis com o front-end.
- Validar e normalizar os modelos JSON esperados pelo front-end.

---
Arquivo criado: `DOCUMENTATION.md`
