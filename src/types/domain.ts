// Tipos de domínio compartilhados entre telas (issue #10).
// Fonte da verdade: extraído de App.tsx; componentes passam a importar daqui.

export interface CleanItem {
  id: string
  name: string
  path: string
  size: number
  count: number
  checked: boolean
  is_registry: boolean
}

export interface CleanCategory {
  id: string
  name: string
  description: string
  items: CleanItem[]
  checked: boolean
}

export interface ScanResult {
  categories: CleanCategory[]
  total_size: number
  total_count: number
}

export interface CleanResult {
  freed_bytes: number
  freed_count: number
  errors: string[]
}

export interface StartupItem {
  name: string
  path: string
  enabled: boolean
  location: string
}

export interface InstalledProgram {
  name: string
  version: string
  publisher: string
  install_date: string
  size: string
  uninstall_string: string
}

export interface FolderSize {
  name: string
  path: string
  size: number
  file_count: number
}

export interface DiskAnalysis {
  path: string
  total_size: number
  folders: FolderSize[]
}

export interface ScanProgress {
  current_category: string
  progress: number
  found_size: number
  found_count: number
}
