param(
    [string]$Password = "stationary-dev-pass",
    [switch]$Trust
)

$repoRoot = Split-Path -Parent $PSScriptRoot
$certDir = Join-Path $repoRoot "certs"
$certPath = Join-Path $certDir "stationary.pfx"

New-Item -ItemType Directory -Force -Path $certDir | Out-Null

if ($Trust) {
    dotnet dev-certs https -ep $certPath -p $Password --trust
} else {
    dotnet dev-certs https -ep $certPath -p $Password
}

Write-Host "Created HTTPS certificate at $certPath"
