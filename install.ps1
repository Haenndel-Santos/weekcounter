param(
    [switch]$EnableStartup
)

$ErrorActionPreference = "Stop"

$appName = "WeekCounter"
$installDir = "C:\Program Files\weekcounter"
$runKey = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run"
$runValueName = "WeekCounter"
$publishExe = Join-Path $PSScriptRoot "bin\Release\net8.0-windows\win-x64\publish\WeekCounter.exe"
$installedExe = Join-Path $installDir "WeekCounter.exe"

function Test-IsAdministrator {
    $identity = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = [Security.Principal.WindowsPrincipal]::new($identity)
    return $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

if (-not (Test-IsAdministrator)) {
    Write-Warning "Installing to '$installDir' usually requires administrator permission."
    Write-Host "Run PowerShell as Administrator, then run:"
    Write-Host "  Set-Location `"$PSScriptRoot`""
    Write-Host "  .\install.ps1"
    Write-Host "Add -EnableStartup if you want the app to start with Windows."
}

if (-not (Test-Path $publishExe)) {
    throw "Published executable not found at '$publishExe'. Run: dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true"
}

New-Item -ItemType Directory -Path $installDir -Force | Out-Null
Copy-Item -Path $publishExe -Destination $installedExe -Force

if ($EnableStartup) {
    New-Item -Path $runKey -Force | Out-Null
    Set-ItemProperty -Path $runKey -Name $runValueName -Value "`"$installedExe`""
    Write-Host "$appName startup entry enabled for the current user."
}

Write-Host "$appName installed to '$installedExe'."
Write-Host "Start it with:"
Write-Host "  & `"$installedExe`""
