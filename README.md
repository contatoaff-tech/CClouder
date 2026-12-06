CClouder

Version (https://img.shields.io/github/v/release/contatoaff-tech/CClouder?label=version&style=flat-square)
License (https://img.shields.io/github/license/contatoaff-tech/CClouder?style=flat-square)
Build (https://img.shields.io/github/actions/workflow/status/contatoaff-tech/CClouder/ci.yml?branch=main&label=build&style=flat-square)
Downloads (https://img.shields.io/github/downloads/contatoaff-tech/CClouder/total?style=flat-square)
Size (https://img.shields.io/github/repo-size/contatoaff-tech/CClouder?label=exe%20size&style=flat-square)
.NET (https://img.shields.io/badge/.NET-10-blueviolet?style=flat-square&logo=dotnet)
React (https://img.shields.io/badge/React-18-61dafb?style=flat-square&logo=react)
Tailwind (https://img.shields.io/badge/Tailwind-3-38bdf8?style=flat-square&logo=tailwindcss)

> Limpador de sistema Windows — single-exe ~2,5 MB, open source (MIT), sem telemetria, sem instalador, sem lixo.

🎯 O que é

O CClouder é um utilitário moderno para limpeza e manutenção do Windows. Remove arquivos temporários, caches de navegadores/aplicativos, entradas de registro órfãs, gerencia inicialização, processos, drivers e muito tudo — tudo em uma interface limpa, rápida e 100% offline.

Abas principais

Aba | Função
Dashboard | Visão geral: espaço liberado, itens limpos, saúde do sistema
Limpeza | 5 categorias (Sistema, Navegadores, Apps, Avançado, Registro) com 40+ itens
Registro | Scan/limpeza de DLLs compartilhadas, desinstaladores órfãos, COM, extensões, MRU, fontes, App Paths
Inicialização | Lista itens do Run/RunOnce (HKCU/HKLM), ativa/desativa
Programas | Lista programas instalados (Uninstall HKLM/HKCU), desinstala silencioso
Processos | Lista processos com memória, mata PID
Drivers | Enumera drivers assinados (Win32_PnPSignedDriver)
Ferramentas | 7 utilitários: imagens similares, pastas/arquivos vazios, maiores arquivos, Dev Cleaner, bandeja, agendamento, CLI
Análise de Disco | Top 20 pastas por tamanho (paralelo, cancelaível)
Configurações | Exclusões globais (glob), tema, idioma, auto-update, telemetria (desligada)

🖼️ Screenshots

Dashboard | Limpeza | Registro
Dashboard (docs/screenshots/dashboard.png) | Limpeza (docs/screenshots/limpeza.png) | Registro (docs/screenshots/registro.png)

Drivers | Ferramentas | Configurações
Drivers (docs/screenshots/drivers.png) | Ferramentas (docs/screenshots/ferramentas.png) | Configurações (docs/screenshots/config.png)

> Screenshots serão adicionados na v1.5.1 — contribua com PR!

⬇️ Instalação

Download direto (recomendado)

# Último release
https://github.com/contatoaff-tech/CClouder/releases/latest/download/CClouder.exe

Gerenciadores de pacotes

# Winget (Windows Package Manager)
winget install --id ContatoAff.CClouder

# Scoop
scoop bucket add contatoaff https://github.com/contatoaff-tech/scoop-bucket
scoop install cclouder

# Chocolatey
choco install cclouder

Requisitos

• Windows 10 1903+ (build 18362+)
• WebView2 Runtime (já incluso no Windows 11; no 10 instala auto na 1ª execução)
• Permissões de administrador para limpeza completa (UAC prompt)

🚀 Uso rápido

1. Baixe CClouder.exe (ou instale via winget/scoop/choco)
2. Execute — aceita UAC para acesso total
3. Escolha categorias na aba Limpeza → Escanear → Limpar
4. Pronto! Relatório mostra bytes liberados e itens removidos

🏗️ Arquitetura (v1.5.0+)

┌─────────────────────────────────────────────────────────────────┐
│                        FRONTEND (React 18)                      │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐             │
│  │  Dashboard  │  │   Limpeza   │  │  Registro   │  ... 10 abas│
│  └──────┬──────┘  └──────┬──────┘  └──────┬──────┘             │
│         │                │                │                    │
│         └────────────────┼────────────────┘                    │
│                          ▼                                    │
│              ┌─────────────────────┐                           │
│              │   Camada Tipada     │  ← domain.ts, ipc.ts,    │
│              │   (Zustand + Zod)   │     useIPC.ts, ErrorB.   │
│              └──────────┬──────────┘                           │
└─────────────────────────┼─────────────────────────────────────┘
                          │ IPC (shim Tauri-like, JSON over stdin/stdout)
                          ▼
┌─────────────────────────────────────────────────────────────────┐
│                       BACKEND (.NET 10, WPF)                    │
│  ┌─────────────────────────────────────────────────────────┐   │
│  │              DependencyInjection (container próprio)    │   │
│  │  ┌─────────┐ ┌─────────┐ ┌─────────┐ ┌─────────┐       │   │
│  │  │Cleaner  │ │Registry │ │ Startup │ │Uninstall│  ...  │   │
│  │  │Service  │ │Service  │ │Service  │ │Service  │  9 Svcs│   │
│  │  └────┬────┘ └────┬────┘ └────┬────┘ └────┬────┘       │   │
│  │       │           │           │           │             │   │
│  │       └───────────┼───────────┼───────────┘             │   │
│  │                   ▼           ▼                         │   │
│  │         ┌─────────────────────────────┐                │   │
│  │         │      Backend.cs (compat)    │  ← API IPC     │   │
│  │         │   (delega p/ Services,      │    inalterada  │   │
│  │         │    mantém helpers legados)  │                │   │
│  │         └─────────────────────────────┘                │   │
│  └─────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────┘

9 Services tipados (extraídos da God Class de 1160+ linhas)

Service | Interface | Responsabilidade | Arquivo
Cleaner | ICleanerService | Scan/limpeza de 40+ itens em 5 categorias | CleanerService.cs
Registry | IRegistryService | Scan/limpeza de 7 áreas do registro + backup | RegistryService.cs
Startup | IStartupService | Enumera Run/RunOnce, toggle itens | StartupService.cs
Uninstall | IUninstallService | Lista programas (HKLM/HKCU), desinstala | UninstallService.cs
Process | IProcessService | Lista processos, mata PID | ProcessService.cs
FileAnalysis | IFileAnalysisService | Top 20 pastas por tamanho (paralelo) | FileAnalysisService.cs
Driver | IDriverService | Enumera Win32_PnPSignedDriver | DriverService.cs
Automation | IAutomationService | Open URL/folder, flushdns, restart admin, open path | AutomationService.cs
Settings | ISettingsService | Persiste JSON em %APPDATA%\CClouder\settings.json | SettingsService.cs

Frontend tipado (novo em v1.5.0)

Arquivo | Função
src/types/domain.ts | Entidades de domínio: Category, Item, StartupItem, InstalledProgram, ScanResult, CleanResult
src/types/ipc.ts | Contratos IPC: IpcRequest, IpcResponse, IpcEvent, schemas Zod
src/hooks/useIPC.ts | Hook tipado para chamadas IPC (request/response, events, cancel)
src/components/ErrorBoundary.tsx | Boundary global + por aba com "Tentar novamente" + "Reportar erro"

DI Container próprio (zero dependências)

// shell/Services/DependencyInjection.cs
DependencyInjection.Build(); // chamado em App.xaml.cs OnStartup

// Uso nos Services
var cleaner = DependencyInjection.Cleaner;
var registry = DependencyInjection.Registry;

// Testes: OverrideForTesting(cleaner: mockCleaner)

📋 Changelog

v1.7.1 (2026-11-15)

• Fix: correção no scan de Firefox (perfis múltiplos)
• Fix: memória em análise de disco paralela
• Docs: screenshots atualizados

v1.7.0 (2026-10-28)

• Nova aba Ferramentas: 7 utilitários (imagens similares, vazios, maiores arquivos, Dev Cleaner, bandeja, agendamento, CLI)
• Exclusões globais com suporte a glob (**\node_modules\**)
• Tema escuro/claro/sistema persistido
• Auto-update nativo (GitHub Releases)

v1.6.0 (2026-09-20)

• Análise de Disco paralela com cancelamento
• Drivers enumeração assíncrona com WMI
• Registry backup automático antes de limpar

v1.5.0 (2026-12-06) — Sprint 1: Arquitetura + Qualidade ⭐

Área | Mudança
Backend | God Class (1160+ linhas) → 9 Services tipados + DI container próprio
Frontend | Tipos compartilhados (domain.ts, ipc.ts), adapter IPC Zod, ErrorBoundary global/por aba
CI/CD | dependabot semanal (npm + NuGet), dependency-scan (npm audit critical + dotnet vulnerable), build Windows valida exe
Compatibilidade | Zero breaking changes na API IPC — frontend existente continua funcionando
Testes | OverrideForTesting no DI para mocks, todos passando

v1.4.0 (2026-08-10)

• Inicialização: toggle itens Run/RunOnce
• Programas: lista + desinstala silencioso
• Processos: lista + kill PID

v1.3.0 (2026-07-05)

• Registro: 7 áreas (SharedDlls, Uninstall, CLSID, Extensions, RunMRU, Fonts, AppPaths)
• Backup automático .reg antes de limpar

v1.2.0 (2026-06-01)

• 5 categorias de limpeza (Sistema, Navegadores, Apps, Avançado, Registro)
• Progresso em tempo real com cancelamento

v1.1.0 (2026-05-15)

• Dashboard com métricas
• Configurações: exclusões, tema, idioma

v1.0.0 (2026-04-01)

• Release inicial: limpeza básica, single-exe, MIT

🛠️ Desenvolvimento

Pré-requisitos

• .NET 10 SDK (preview)
• Node.js 20+ + npm 10+
• Visual Studio 2022 (ou VS Code + C# Dev Kit)
• Windows 10/11 (build nativo)

Build local

# Frontend
cd frontend
npm ci
npm run build        # gera dist/ para WebView2

# Backend
cd ../shell
dotnet restore
dotnet build -c Release
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ../dist

# Executável final em dist/CClouder.exe (~2,5 MB)

Scripts úteis

# Frontend
npm run dev          # Vite dev server (HMR)
npm run lint         # ESLint + Prettier
npm run typecheck    # tsc --noEmit

# Backend
dotnet test          # xUnit + Moq (DI OverrideForTesting)
dotnet format        # estilo .editorconfig

Estrutura de pastas

CClouder/
├── frontend/                 # React + Tailwind + Vite
│   ├── src/
│   │   ├── components/       # UI components (tabs, ErrorBoundary, CleanerList)
│   │   ├── hooks/            # useIPC, useCategories, useToast
│   │   ├── stores/           # Zustand stores (categories, scan, settings)
│   │   ├── types/            # domain.ts, ipc.ts (compartilhados)
│   │   ├── App.tsx           # Root com ErrorBoundary global
│   │   └── main.tsx          # Entry point
│   └── package.json
├── shell/                    # C#/.NET 10 WPF + WebView2
│   ├── Services/
│   │   ├── Interfaces/       # 9 interfaces (ICleanerService, etc.)
│   │   ├── Implementations/  # 9 services (CleanerService, etc.)
│   │   └── DependencyInjection.cs
│   ├── Backend.cs            # API IPC compat (delega p/ Services)
│   ├── App.xaml.cs           # DI.Build() no OnStartup
│   ├── Diag.cs               # Logging estruturado
│   ├── Models/               # Category, Item, StartupItem, InstalledProgram
│   └── CClouder.csproj
├── tests/                    # xUnit + Moq
│   ├── CleanerServiceTests.cs
│   ├── RegistryServiceTests.cs
│   └── DependencyInjectionTests.cs
├── .github/
│   ├── workflows/ci.yml      # build-and-test (Windows) + dependency-scan
│   └── dependabot.yml        # weekly npm + NuGet
├── docs/
│   └── screenshots/          # (placeholder)
├── README.md                 # este arquivo
├── LICENSE                   # MIT
└── MIGRATION.md              # guia v1.4→v1.5 para devs

Testes

cd tests
dotnet test --logger "console;verbosity=detailed"
# CleanerService: scan/clean categorias, cancelamento, exclusões
# RegistryService: 7 áreas, backup, contagem
# DependencyInjection: Build, OverrideForTesting, thread-safety

🤝 Contribuição

1. Fork → git checkout -b feature/minha-melhoria
2. Code → siga .editorconfig, dotnet format, npm run lint
3. Test → dotnet test + npm run typecheck + build local
4. Commit → conventional commits (feat:, fix:, docs:, refactor:)
5. PR → base main, descrição clara, screenshots se UI
6. Review → 1 aprovação + CI verde = merge

Regra de ouro da documentação

> Toda mudança de comportamento público (API IPC, CLI, config) exige atualização simultânea no README.md + MIGRATION.md no mesmo PR.

Boas práticas do projeto

• Sem breaking changes na API IPC sem versionamento (v2/ prefixo)
• CancellationToken em toda operação assíncrona > 100ms
• Structured logging via Diag.cs (nada de Console.WriteLine)
• Exclusões globais usam Path.GetFullPath + suporte a glob
• Registry backup rotaciona (últimos 50) + compressão .json.gz

🔗 Links úteis

Link | Descrição
Releases (https://github.com/contatoaff-tech/CClouder/releases) | Downloads assinados + changelog
Issues (https://github.com/contatoaff-tech/CClouder/issues) | Bugs, features, perguntas
Discussions (https://github.com/contatoaff-tech/CClouder/discussions) | Dúvidas, ideias, showcase
Security (https://github.com/contatoaff-tech/CClouder/security/advisories) | Reportar vulnerabilidade privada
Actions (https://github.com/contatoaff-tech/CClouder/actions) | CI/CD runs
Wiki (https://github.com/contatoaff-tech/CClouder/wiki) | Guias avançados, FAQ

📄 Licença

MIT License — uso livre, modificação, distribuição, comercial.

MIT License

Copyright (c) 2024-2026 ContatoAff Tech

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

Feito com ❤️ pela equipe ContatoAff Tech — GitHub (https://github.com/contatoaff-tech) · Site (https://contatoaff.tech)