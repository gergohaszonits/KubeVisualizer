#!/usr/bin/env pwsh
# Single entry point: cleans up any previous run first (still running, or left in a
# half-started/orphaned state from a crash or a killed terminal), installs dependencies
# on first run, then starts the backend and frontend together and opens your browser
# once the app is ready.
# Usage: ./start.ps1  (or right-click > Run with PowerShell)

$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

# Optional remote cluster: ./start.ps1 --admin <path\to\admin.conf> --remote <domain-or-ip>
# (single-dash -admin / -remote also work). Parsed by hand because PowerShell
# doesn't understand GNU-style --flags.
$adminConf = $null
$remoteHost = $null
for ($i = 0; $i -lt $args.Count; $i++) {
    switch -Regex ($args[$i]) {
        '^(--?help|-h|-\?|/\?)$' {
            Write-Host @"
KubeVisualizer launcher

Usage:
  ./start.ps1 [--admin <admin.conf>] [--remote <domain or ip>] [--help]

Options:
  --admin  <file>   Use this kubeconfig (e.g. a cluster's admin.conf) instead of
                    ~/.kube/config / `$KUBECONFIG.
  --remote <host>   Replace the host in the kubeconfig's API server URL (port and
                    scheme are kept). Requires --admin. TLS verification is
                    disabled in this mode because admin.conf certs rarely list
                    the remote name/IP.
  -h, --help        Show this help.

Examples:
  ./start.ps1
  ./start.ps1 --admin C:\path\admin.conf
  ./start.ps1 --admin .\admin.conf --remote k8s.example.com
"@
            exit 0
        }
        '^--?admin$'  { $i++; $adminConf = $args[$i] }
        '^--?remote$' { $i++; $remoteHost = $args[$i] }
        default       { throw "Unknown argument '$($args[$i])'. Usage: ./start.ps1 [--admin <admin.conf>] [--remote <domain or ip>]" }
    }
}

if ($remoteHost -and -not $adminConf) { throw "--remote requires --admin <admin.conf>" }
if ($adminConf) {
    if (-not (Test-Path $adminConf)) { throw "admin.conf not found: $adminConf" }
    $env:KUBEVIS_KUBECONFIG = (Resolve-Path $adminConf).Path
    Write-Host "Using kubeconfig: $env:KUBEVIS_KUBECONFIG" -ForegroundColor Cyan
}
else { Remove-Item Env:KUBEVIS_KUBECONFIG -ErrorAction SilentlyContinue }
if ($remoteHost) {
    $env:KUBEVIS_REMOTE = $remoteHost
    Write-Host "Remote API server host: $remoteHost" -ForegroundColor Cyan
}
else { Remove-Item Env:KUBEVIS_REMOTE -ErrorAction SilentlyContinue }

$ports = 5080, 5173   # backend, frontend

function Stop-Port {
    param([int]$Port)

    $owners = Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue |
        Select-Object -ExpandProperty OwningProcess -Unique

    foreach ($processId in $owners) {
        $proc = Get-Process -Id $processId -ErrorAction SilentlyContinue
        if ($proc) {
            Write-Host "  Stopping $($proc.ProcessName) (PID $processId) on port $Port..." -ForegroundColor Yellow
            # /T kills the whole process tree, not just this PID - dotnet/npm/vite all
            # spawn child processes, and killing only the parent tends to leave orphans.
            & taskkill /PID $processId /T /F 2>$null | Out-Null
        }
    }
}

function Wait-PortFree {
    param([int]$Port, [int]$TimeoutSeconds = 5)
    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while ((Get-Date) -lt $deadline) {
        $stillListening = Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue
        if (-not $stillListening) { return }
        Start-Sleep -Milliseconds 200
    }
}

Write-Host "Checking for a previous run..." -ForegroundColor Cyan
foreach ($port in $ports) {
    Stop-Port -Port $port
    Wait-PortFree -Port $port
}

if (-not (Test-Path (Join-Path $PSScriptRoot "node_modules"))) {
    Write-Host "First run: installing dependencies..." -ForegroundColor Cyan
    npm install
}

npm run dev
