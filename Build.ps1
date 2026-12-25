param([string]$Destination = (Join-Path $PSScriptRoot 'GamepadDesk.exe'))
$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) { $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
if (-not (Test-Path -LiteralPath $compiler)) { throw 'Не найден компилятор .NET Framework.' }
$icon = Join-Path $PSScriptRoot 'GamepadDesk.ico'
if (-not (Test-Path -LiteralPath $icon)) { & (Join-Path $PSScriptRoot 'MakeIcon.ps1') -Destination $icon }
$arguments = @('/nologo','/target:winexe','/platform:anycpu','/optimize+','/codepage:65001',
    '/reference:System.Windows.Forms.dll','/reference:System.Drawing.dll','/reference:System.Web.Extensions.dll',
    "/win32icon:$icon","/out:$Destination",(Join-Path $PSScriptRoot 'Native.cs'),
    (Join-Path $PSScriptRoot 'Engine.cs'),(Join-Path $PSScriptRoot 'Gestures.cs'),(Join-Path $PSScriptRoot 'PlayStation.cs'),
    (Join-Path $PSScriptRoot 'Calibration.cs'),(Join-Path $PSScriptRoot 'Startup.cs'),(Join-Path $PSScriptRoot 'ControllerView.cs'),(Join-Path $PSScriptRoot 'Main.cs'))
& $compiler @arguments
if ($LASTEXITCODE -ne 0) { throw "Сборка завершилась с кодом $LASTEXITCODE" }
Write-Output $Destination
