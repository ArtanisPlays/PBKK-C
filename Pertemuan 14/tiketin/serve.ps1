# Jalankan development server CodeIgniter 4 (TIKETIN)
# Otomatis memilih PHP dengan ekstensi intl yang diperlukan CI4.
$ErrorActionPreference = 'Stop'

$port = 8080
$phpCandidates = @(
    @{ Path = 'C:\xampp\php\php.exe'; Args = @('-d', 'extension=intl') },
    @{ Path = 'C:\laragon\bin\php\php-8.1.10-Win32-vs16-x64\php.exe'; Args = @() },
    @{ Path = 'php'; Args = @() }
)

foreach ($cand in $phpCandidates) {
    if ($cand.Path -eq 'php' -or (Test-Path $cand.Path)) {
        $checkArgs = $cand.Args + @('-r', 'exit(extension_loaded("intl") ? 0 : 1);')
        & $cand.Path @checkArgs 2>$null
        if ($LASTEXITCODE -eq 0) {
            Write-Host "Starting TIKETIN (CodeIgniter 4) at http://localhost:$port ..." -ForegroundColor Cyan
            Write-Host "Tekan Ctrl+C untuk menghentikan server." -ForegroundColor DarkGray
            $serveArgs = $cand.Args + @('-S', "localhost:$port", '-t', 'public', 'system/rewrite.php')
            & $cand.Path @serveArgs
            exit $LASTEXITCODE
        }
    }
}

Write-Error "Tidak ditemukan PHP dengan ekstensi 'intl'. Aktifkan extension=intl di php.ini Anda."
