$ErrorActionPreference = 'Stop'
$port = 8086
Write-Host "Starting Hello World Laravel at http://localhost:$port ..." -ForegroundColor Red
php artisan serve --host=127.0.0.1 --port=$port
