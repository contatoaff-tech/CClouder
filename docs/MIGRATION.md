# Migração — Sprint 1 (quick wins aditivos)

Este PR implementa **somente mudanças aditivas de frontend e CI**, verificadas com
`npm ci && npm run build` antes do push. O backend C# **não foi alterado** neste PR
(veja "Por que o backend não entra aqui", abaixo).

## O que entra neste PR

| Arquivo | Issue | O que é |
|---|---|---|
| `src/types/domain.ts` | #10 | Tipos de domínio extraídos de `App.tsx` (fonte única) |
| `src/types/ipc.ts` | #5 (etapa 1) | Adapter IPC tipado sobre `@tauri-apps/api` — adoção incremental |
| `src/types/index.ts` | #10 | Barrel de exportação |
| `src/components/ErrorBoundary.tsx` | #14 | Boundary sem dependências novas, com "Tentar novamente" e "Reportar erro" |
| `src/App.tsx` (edit) | #10, #14 | Importa tipos de `./types`; envolve o conteúdo de `<main>` em `<ErrorBoundary key={activeTab}>` — trocar de aba remonta o boundary e limpa o erro (isolamento por aba com um só componente) |
| `src/main.tsx` (edit) | #14 | Boundary global em volta de `<App />` |
| `.github/dependabot.yml` | #13 | npm (semanal) + nuget (semanal), agrupando minor/patch |
| `.github/workflows/ci.yml` (edit) | #13 | Job `dependency-scan`: `npm audit --audit-level=high` e `dotnet list package --vulnerable --include-transitive` (falha em high/critical) |

## Por que o backend não entra aqui

A refatoração do `Backend.cs` (issues #1, #2, #12, #17) exige compilar e testar
`net10.0-windows` no runner Windows. Este ambiente é Linux e não possui o SDK do
.NET, então qualquer commit de C# daqui iria direto para o CI **sem verificação
local** — o oposto do combinado (entregar pronto e verificado). Proposta:

1. Este PR (frontend + CI) é aprovado e mergeado primeiro.
2. PR seguinte: extração de services em `shell/Services/` + DI, aberto pelo time
   (ou por mim, em outro commit) e validado pelo job `Testes do backend` já
   existente no CI.

## Descobertas da análise (issues parcialmente resolvidas)

- **#11 (CancellationToken):** `cancel_scan` já existe no backend e no frontend
  (`handleCancelScan` + botão no `ScanProgressModal`). Falta auditar o backend
  para garantia de < 2s — ação sugerida no PR de backend.
- **#3 (Logging):** `Diag.cs` já faz log estruturado com rotação diária e
  redaction de segredos. A troca por Serilog vira decisão do CTO (custo/benefício),
  não é dívida urgente.
- **#15 (reduced-motion):** media query já existe em `src/index.css`.
- **#12 (exclusões):** `Tools.cs` já normaliza com `Path.GetFullPath`, bloqueia
  reparse points e pastas do sistema. Suporte a glob (`**\node_modules\**`)
  permanece como enhancement.

Sugestão: comentar essas issues com o que já existe e reavaliar escopo no
próximo planejamento.

## Como adotar (time)

1. Review e merge deste PR.
2. Componentes novos devem importar tipos de `src/types` (não redeclarar).
3. Chamadas IPC novas devem passar por `src/ipc.ts` — o restante de `App.tsx`
   migra para os helpers no PR dos stores (#4).
4. O job `dependency-scan` roda em `ubuntu-latest`; se apontar vulnerabilidade,
   o PR correspondente do dependabot resolve — não desabilitar o job.
