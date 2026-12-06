// Adapter IPC tipado — primeira etapa da issue #5.
// Contratos baseados nos comandos usados hoje em App.tsx; adoção incremental.
// Nenhum componente é obrigado a migrar neste PR: App.tsx só passa a usar os tipos.

import { invoke } from '@tauri-apps/api/core'
import { listen } from '@tauri-apps/api/event'
import type {
  CleanCategory,
  CleanItem,
  CleanResult,
  DiskAnalysis,
  InstalledProgram,
  ScanProgress,
  ScanResult,
  StartupItem,
} from './domain'

export type ThemeSetting = 'dark' | 'light' | 'system'

export interface AppSettings {
  theme?: ThemeSetting
  confirm_delete?: boolean
  [key: string]: unknown
}

// — Comandos —

export const getCategories = (): Promise<CleanCategory[]> =>
  invoke<CleanCategory[]>('get_categories')

export const getStartupItems = (): Promise<StartupItem[]> =>
  invoke<StartupItem[]>('get_startup_items')

export const getInstalledPrograms = (): Promise<InstalledProgram[]> =>
  invoke<InstalledProgram[]>('get_installed_programs')

export const startScan = (selectedCategories: string[]): Promise<unknown> =>
  invoke('start_scan', { app: null, state: null, selected_categories: selectedCategories })

export const cancelScan = (): Promise<unknown> =>
  invoke('cancel_scan')

export const cleanSelected = (items: CleanItem[]): Promise<CleanResult> =>
  invoke<CleanResult>('clean_selected', { items })

export const analyzeDisk = (path: string): Promise<DiskAnalysis> =>
  invoke<DiskAnalysis>('analyze_disk', { path })

export const openFolder = (path: string): Promise<unknown> =>
  invoke('open_folder', { path })

export const toggleStartupItem = (path: string, enable: boolean): Promise<unknown> =>
  invoke('toggle_startup_item', { path, enable })

export const uninstallProgram = (name: string): Promise<unknown> =>
  invoke('uninstall_program', { name })

export const getSettings = (): Promise<AppSettings> =>
  invoke<AppSettings>('get_settings')

// — Eventos —
// `listen` do Tauri devolve Promise<UnlistenFn>; os helpers abaixo normalizam
// o cleanup para uma função síncrona, pronta para useEffect.

type Cleanup = () => void

export function onScanProgress(handler: (p: ScanProgress) => void): Cleanup {
  let unlisten: Cleanup | null = null
  listen<ScanProgress>('scan-progress', (e) => handler(e.payload))
    .then((f) => { unlisten = f })
  return () => { unlisten?.() }
}

export function onScanComplete(handler: (r: ScanResult) => void): Cleanup {
  let unlisten: Cleanup | null = null
  listen<ScanResult>('scan-complete', (e) => handler(e.payload))
    .then((f) => { unlisten = f })
  return () => { unlisten?.() }
}
