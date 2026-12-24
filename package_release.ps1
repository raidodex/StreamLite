$ErrorActionPreference = 'Stop'

$dir = $PSScriptRoot
& powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $dir 'build_streamlite.ps1')
if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE" }

$dist = Join-Path $dir 'dist'
$stage = Join-Path $dist 'stage'
if (Test-Path $stage) { Remove-Item -Recurse -Force $stage }
New-Item -ItemType Directory -Force -Path $stage | Out-Null

$exe = Join-Path $dir 'StreamLite.exe'
Copy-Item $exe $stage
Copy-Item (Join-Path $dir 'Microsoft.Web.WebView2.Core.dll') $stage
Copy-Item (Join-Path $dir 'Microsoft.Web.WebView2.WinForms.dll') $stage
Copy-Item (Join-Path $dir 'WebView2Loader.dll') $stage
Copy-Item (Join-Path $dir 'README.md') $stage
Copy-Item (Join-Path $dir 'LICENSE') $stage
Copy-Item (Join-Path $dir 'CONTRIBUTING.md') $stage

New-Item -ItemType Directory -Force -Path (Join-Path $stage 'assets') | Out-Null
Copy-Item (Join-Path $dir 'assets\StreamLite.ico') (Join-Path $stage 'assets\')

New-Item -ItemType Directory -Force -Path (Join-Path $stage 'scripts') | Out-Null
Copy-Item (Join-Path $dir 'scripts\bench_watts.ps1') (Join-Path $stage 'scripts\')
Copy-Item (Join-Path $dir 'scripts\Launch_Netflix_HWDRM.ps1') (Join-Path $stage 'scripts\')

$ver = '1.0.0'
$zipName = "StreamLite-v$ver-win-x64.zip"
$zip = Join-Path $dist $zipName
if (Test-Path $zip) { Remove-Item -Force $zip }
Compress-Archive -Path "$stage\*" -DestinationPath $zip -Force
Remove-Item -Recurse -Force $stage

$sha = (Get-FileHash $zip -Algorithm SHA256).Hash
$exeSha = (Get-FileHash $exe -Algorithm SHA256).Hash
@(
    "$sha  $zipName",
    "$exeSha  StreamLite.exe"
) | Set-Content (Join-Path $dist 'SHA256SUMS.txt')

Write-Host ("Packaged OK: {0} ({1:N1} KB)" -f $zip, ((Get-Item $zip).Length / 1KB))
Write-Host ("ZIP SHA256:  {0}" -f $sha)
Write-Host ("EXE SHA256:  {0}" -f $exeSha)
