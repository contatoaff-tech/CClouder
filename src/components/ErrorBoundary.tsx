import { Component, type ErrorInfo, type ReactNode } from 'react'

interface Props {
  children: ReactNode
}

interface State {
  error: Error | null
}

/**
 * ErrorBoundary sem dependências externas (issue #14).
 * Uso global (main.tsx) e por aba (App.tsx, com key={activeTab} — a troca de
 * aba remonta o boundary e limpa o estado de erro).
 */
export default class ErrorBoundary extends Component<Props, State> {
  state: State = { error: null }

  static getDerivedStateFromError(error: Error): State {
    return { error }
  }

  componentDidCatch(error: Error, info: ErrorInfo) {
    console.error('[CClouder] Erro na interface:', error, info.componentStack)
  }

  private reset = () => this.setState({ error: null })

  render() {
    if (this.state.error) {
      return (
        <div className="flex h-full w-full items-center justify-center p-8">
          <div className="max-w-md text-center">
            <h2 className="mb-2 text-lg font-semibold">Algo deu errado nesta aba</h2>
            <p className="mb-4 text-sm text-[var(--muted)]">
              A interface se recuperou. As demais abas continuam funcionando.
            </p>
            <pre className="mb-4 max-h-32 overflow-auto rounded-lg border border-[var(--border)] bg-[var(--card)] p-3 text-left text-xs text-[var(--muted)]">
              {String(this.state.error?.message || this.state.error)}
            </pre>
            <div className="flex justify-center gap-2">
              <button
                onClick={this.reset}
                className="rounded-lg bg-[var(--accent)] px-4 py-2 text-sm text-white hover:opacity-90"
              >
                Tentar novamente
              </button>
              <a
                href="https://github.com/contatoaff-tech/CClouder/issues/new"
                target="_blank"
                rel="noreferrer"
                className="rounded-lg border border-[var(--border)] px-4 py-2 text-sm hover:bg-[var(--card)]"
              >
                Reportar erro
              </a>
            </div>
          </div>
        </div>
      )
    }
    return this.props.children
  }
}
