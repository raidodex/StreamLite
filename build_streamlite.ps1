$ErrorActionPreference = 'Stop'
$dir = Split-Path -Parent $MyInvocation.MyCommand.Path
$libDir = Join-Path $dir 'lib'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { $csc = (Get-Command csc.exe -ErrorAction SilentlyContinue).Source }
if (-not $csc -or -not (Test-Path $csc)) { throw '.NET Framework 4.x csc.exe not found.' }

$needed = @(
    @{ Name = 'Microsoft.Web.WebView2.Core.dll'; NuGetRel = 'lib\net45\Microsoft.Web.WebView2.Core.dll' },
    @{ Name = 'Microsoft.Web.WebView2.WinForms.dll'; NuGetRel = 'lib\net45\Microsoft.Web.WebView2.WinForms.dll' },
    @{ Name = 'WebView2Loader.dll'; NuGetRel = 'runtimes\win-x64\native\WebView2Loader.dll' }
)

function Find-Wv2File([string]$fileName, [string]$nuRel) {
    $candidates = @(
        (Join-Path $dir $fileName),
        (Join-Path $libDir $fileName)
    )
    foreach ($c in $candidates) { if (Test-Path $c) { return $c } }

    $nugetRoot = Join-Path $env:USERPROFILE '.nuget\packages\microsoft.web.webview2'
    if (Test-Path $nugetRoot) {
        $ver = Get-ChildItem $nugetRoot -Directory | Sort-Object Name -Descending | Select-Object -First 1
        if ($ver) {
            $p = Join-Path $ver.FullName $nuRel
            if (Test-Path $p) { return $p }
        }
    }
    foreach ($base in @(
        (Join-Path $env:LOCALAPPDATA 'Microsoft\TeamsMeetingAdd-in'),
        (Join-Path ${env:ProgramFiles(x86)} 'Microsoft\EdgeWebView\Application')
    )) {
        if (Test-Path $base) {
            $hit = Get-ChildItem $base -Filter $fileName -Recurse -ErrorAction SilentlyContinue | Where-Object { $_.FullName -match 'x64|net4' -or $fileName -ne 'WebView2Loader.dll' } | Select-Object -First 1
            if ($hit) { return $hit.FullName }
        }
    }
    return $null
}

$missing = @()
foreach ($n in $needed) {
    $dst = Join-Path $dir $n.Name
    if (-not (Test-Path $dst)) {
        $found = Find-Wv2File $n.Name $n.NuGetRel
        if ($found) { Copy-Item $found $dst -Force } else { $missing += $n }
    }
}

if ($missing.Count -gt 0) {
    Write-Host 'Fetching Microsoft.Web.WebView2 NuGet package for local SDK DLLs...'
    $tmpPkg = Join-Path $env:TEMP 'streamlite_wv2_nuget'
    if (Test-Path $tmpPkg) { Remove-Item -Recurse -Force $tmpPkg }
    New-Item -ItemType Directory -Force -Path $tmpPkg | Out-Null
    $nupkg = Join-Path $tmpPkg 'Microsoft.Web.WebView2.zip'
    Invoke-WebRequest -UseBasicParsing -Uri 'https://www.nuget.org/api/v2/package/Microsoft.Web.WebView2/1.0.2903.40' -OutFile $nupkg
    Expand-Archive -Path $nupkg -DestinationPath (Join-Path $tmpPkg 'ext') -Force
    New-Item -ItemType Directory -Force -Path $libDir | Out-Null
    foreach ($n in $needed) {
        $srcFile = Join-Path (Join-Path $tmpPkg 'ext') $n.NuGetRel
        if (-not (Test-Path $srcFile)) { throw "Missing $($n.Name) inside WebView2 package." }
        Copy-Item $srcFile (Join-Path $libDir $n.Name) -Force
        Copy-Item $srcFile (Join-Path $dir $n.Name) -Force
    }
    Remove-Item -Recurse -Force $tmpPkg -ErrorAction SilentlyContinue
}

$exe = Join-Path $dir 'StreamLite.exe'
$src = Join-Path $dir 'StreamLite.cs'
$refCore = Join-Path $dir 'Microsoft.Web.WebView2.Core.dll'
$refWf = Join-Path $dir 'Microsoft.Web.WebView2.WinForms.dll'
$ico = Join-Path $dir 'assets\StreamLite.ico'
$ico64 = Join-Path $dir 'assets\StreamLite_icon_64.png'

$cscArgs = @('/nologo', '/target:winexe', '/platform:x64', '/optimize+')
if (Test-Path $ico) { $cscArgs += ("/win32icon:$ico") }
if (Test-Path $ico64) { $cscArgs += ("/resource:$ico64,StreamLite.icon64.png") }
$cscArgs += @("/out:$exe", '/r:System.dll', '/r:System.Drawing.dll', '/r:System.Windows.Forms.dll', '/r:System.Web.Extensions.dll', "/r:$refCore", "/r:$refWf", $src)
& $csc @cscArgs

if ($LASTEXITCODE -ne 0) { throw "StreamLite compile failed ($LASTEXITCODE)" }
$sz = [math]::Round((Get-Item $exe).Length / 1KB, 1)
Write-Host ("Built OK: {0} ({1:N1} KB)" -f $exe, $sz)
