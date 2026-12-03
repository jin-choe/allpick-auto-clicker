$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { throw "csc.exe not found at $csc" }

$dist = Join-Path $root 'dist'
New-Item -ItemType Directory -Path $dist -Force | Out-Null

$exePath = Join-Path $dist 'AllpickAutoClicker.exe'
$icoPath = Join-Path $root 'assets\app.ico'

& $csc /nologo /target:winexe /optimize+ /platform:anycpu `
  /win32icon:$icoPath `
  /out:$exePath `
  /r:System.dll `
  /r:System.Drawing.dll `
  /r:System.Windows.Forms.dll `
  (Join-Path $root 'src\AssemblyInfo.cs') `
  (Join-Path $root 'src\NativeInput.cs') `
  (Join-Path $root 'src\MainForm.cs') `
  (Join-Path $root 'src\Program.cs')

if ($LASTEXITCODE -ne 0) { throw "Compilation failed with exit code $LASTEXITCODE" }

$zipPath = Join-Path $dist 'AllpickAutoClicker-v1.0.0-win.zip'
python -c "
import pathlib, zipfile
dist = pathlib.Path(r'$dist')
zip_path = pathlib.Path(r'$zipPath')
with zipfile.ZipFile(zip_path, 'w', zipfile.ZIP_DEFLATED) as zf:
    zf.write(dist / 'AllpickAutoClicker.exe', 'AllpickAutoClicker.exe')
    zf.write(pathlib.Path(r'$root') / 'README.md', 'README.txt')
    zf.write(pathlib.Path(r'$root') / 'LICENSE', 'LICENSE.txt')
"

$hExe = (Get-FileHash $exePath -Algorithm SHA256).Hash
$hZip = (Get-FileHash $zipPath -Algorithm SHA256).Hash
$sumText = @"
$hExe  AllpickAutoClicker.exe
$hZip  AllpickAutoClicker-v1.0.0-win.zip
"@
Set-Content -Path (Join-Path $dist 'SHA256SUMS.txt') -Value $sumText -Encoding UTF8

Write-Output ("EXE_SIZE=" + (Get-Item $exePath).Length)
Write-Output ("ZIP_SIZE=" + (Get-Item $zipPath).Length)
Write-Output ("EXE_SHA256=" + $hExe)
Write-Output ("ZIP_SHA256=" + $hZip)
