@echo off
setlocal
cd /d "%~dp0"

set PORT=8080

if exist "C:\xampp\php\php.exe" goto :run_xampp
if exist "C:\laragon\bin\php\php-8.1.10-Win32-vs16-x64\php.exe" goto :run_laragon
goto :run_system

:run_xampp
echo Starting TIKETIN [CodeIgniter 4] with XAMPP PHP at http://localhost:%PORT% ...
echo Press Ctrl+C to stop the server.
"C:\xampp\php\php.exe" -d extension=intl -S localhost:%PORT% -t public system\rewrite.php
goto :eof

:run_laragon
echo Starting TIKETIN [CodeIgniter 4] with Laragon PHP at http://localhost:%PORT% ...
echo Press Ctrl+C to stop the server.
"C:\laragon\bin\php\php-8.1.10-Win32-vs16-x64\php.exe" -S localhost:%PORT% -t public system\rewrite.php
goto :eof

:run_system
echo Starting TIKETIN [CodeIgniter 4] with system PHP at http://localhost:%PORT% ...
echo Press Ctrl+C to stop the server.
php -S localhost:%PORT% -t public system\rewrite.php
goto :eof
