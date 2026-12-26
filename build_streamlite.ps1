$ErrorActionPreference = 'Stop'
$dir = Split-Path -Parent $MyInvocation.MyCommand.Path
$libDir = Join-Path $dir 'lib'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { $csc = (Get-Command csc.exe -ErrorAction SilentlyContinue).Source }
if (-not $csc -or -not (Test-Path $csc)) { throw '.NET Framework 4.x csc.exe not found.' }

$nupkgSha256 = '8A8841B6D78C40010D7340287FD55E1355C717568ACA7ABCC3A14A86280BABF7'
$nupkgSha512 = 'DD447D7526E82A0E4522447D0E861F347AD72F2A73DFA82CCA2537F633AFE54B2764C2D437F717CF22AEB339641F79C04F9CBCE0B68A100EEF716BD58C1A8989'

$needed = @(
    @{ Name = 'Microsoft.Web.WebView2.Core.dll'; NuGetRel = 'lib\net462\Microsoft.Web.WebView2.Core.dll'; Sha256 = '7C269AF2B6FF690BCB65D7812DB82843112B9BC0DCDF5B304E99255996A8C1B4' },
    @{ Name = 'Microsoft.Web.WebView2.WinForms.dll'; NuGetRel = 'lib\net462\Microsoft.Web.WebView2.WinForms.dll'; Sha256 = '4F5D619636A3121BF5F35CC5D1111196BE62AE2EF568318CD07B9C02C3F7A3B9' },
    @{ Name = 'WebView2Loader.dll'; NuGetRel = 'runtimes\win-x64\native\WebView2Loader.dll'; Sha256 = '1F278B330448CEFCCFBC2691FAE525B9DFD47E4768F1286857E45EA0DF07FF3F' }
)

function Assert-FileHash([string]$path, [string]$alg, [string]$expected) {
    $actual = (Get-FileHash $path -Algorithm $alg).Hash
    if ($actual -ne $expected) {
        throw "$alg mismatch for ${path}: expected $expected, got $actual"
    }
}

function Assert-MicrosoftSignedDll([string]$path, [string]$expectedSha256) {
    Assert-FileHash $path 'SHA256' $expectedSha256
    $sig = Get-AuthenticodeSignature $path
    if ($sig.Status -ne 'Valid' -or $sig.SignerCertificate.Subject -notmatch 'Microsoft Corporation') {
        throw "Authenticode signature check failed for ${path}: Status=$($sig.Status) Subject=$($sig.SignerCertificate.Subject)"
    }
}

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
    if (Test-Path $dst) {
        Assert-MicrosoftSignedDll $dst $n.Sha256
    } else {
        $found = Find-Wv2File $n.Name $n.NuGetRel
        if ($found) {
            Assert-MicrosoftSignedDll $found $n.Sha256
            Copy-Item $found $dst -Force
        } else {
            $missing += $n
        }
    }
}

if ($missing.Count -gt 0) {
    Write-Host 'Fetching Microsoft.Web.WebView2 NuGet package for local SDK DLLs...'
    $tmpPkg = Join-Path $env:TEMP 'streamlite_wv2_nuget'
    if (Test-Path $tmpPkg) { Remove-Item -Recurse -Force $tmpPkg }
    New-Item -ItemType Directory -Force -Path $tmpPkg | Out-Null
    $nupkg = Join-Path $tmpPkg 'Microsoft.Web.WebView2.zip'
    [Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12
    Invoke-WebRequest -UseBasicParsing -Uri 'https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/1.0.3240.44/microsoft.web.webview2.1.0.3240.44.nupkg' -OutFile $nupkg
    Assert-FileHash $nupkg 'SHA256' $nupkgSha256
    Assert-FileHash $nupkg 'SHA512' $nupkgSha512
    Expand-Archive -Path $nupkg -DestinationPath (Join-Path $tmpPkg 'ext') -Force
    New-Item -ItemType Directory -Force -Path $libDir | Out-Null
    foreach ($n in $needed) {
        $srcFile = Join-Path (Join-Path $tmpPkg 'ext') $n.NuGetRel
        if (-not (Test-Path $srcFile)) { throw "Missing $($n.Name) inside WebView2 package." }
        Assert-MicrosoftSignedDll $srcFile $n.Sha256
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
