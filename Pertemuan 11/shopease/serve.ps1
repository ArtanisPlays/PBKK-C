$ErrorActionPreference = 'Stop'
$port = 8084
$phpCandidates = @(
    @{ Path = 'C:\xampp\php\php.exe'; Args = @('-d', 'extension=intl') },
    @{ Path = 'php'; Args = @() }
)
foreach ($cand in $phpCandidates) {
    if ($cand.Path -eq 'php' -or (Test-Path $cand.Path)) {
        $checkArgs = $cand.Args + @('-r', 'exit(extension_loaded("intl") ? 0 : 1);')
        & $cand.Path @checkArgs 2>$null
        if ($LASTEXITCODE -eq 0) {
            Write-Host "Starting ShopEase Pertemuan 11 (Auth CI4) at http://localhost:$port ..." -ForegroundColor Cyan
            $serveArgs = $cand.Args + @('-S', "localhost:$port", '-t', 'public', 'system/rewrite.php')
            & $cand.Path @serveArgs
            exit $LASTEXITCODE
        }
    }
}
Write-Error "Tidak ditemukan PHP dengan ekstensi intl."
