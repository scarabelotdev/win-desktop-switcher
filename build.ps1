param(
    [switch]$FrameworkCsc
)
$ErrorActionPreference = "Stop"

if ($FrameworkCsc) {
    $csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
    if (-not (Test-Path $csc)) { throw "csc.exe not found at $csc" }
    New-Item -ItemType Directory -Force -Path dist | Out-Null
    & $csc /nologo /target:winexe /optimize+ /out:dist\WinDesktopSwitcher.exe src\DesktopSwitcher.cs
    Write-Host "Built dist\WinDesktopSwitcher.exe (native .NET Framework 4.x, ~18 KB)"
} else {
    dotnet build WinDesktopSwitcher.csproj -c Release
}
