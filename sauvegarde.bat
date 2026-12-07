@echo off
chcp 65001 > nul
setlocal EnableDelayedExpansion

set MYSQLDUMP=C:\wamp64\bin\mysql\mysql8.0.31\bin\mysqldump.exe
if not exist "%MYSQLDUMP%" for %%f in (C:\wamp64\bin\mysql\*\bin\mysqldump.exe) do set MYSQLDUMP=%%~f
if not exist "%MYSQLDUMP%" set MYSQLDUMP=mysqldump.exe

cd /d "%~dp0"

if not exist "sauvegardes" mkdir "sauvegardes"

for /f %%i in ('powershell -NoProfile -Command "Get-Date -Format yyyy-MM-dd_HH-mm"') do set HORODATAGE=%%i

echo ==========================================================
echo   Mouton Boutique - sauvegarde de la base
echo ==========================================================
echo.
echo Fichier : sauvegardes\mouton_boutique_%HORODATAGE%.sql
echo.

set /p ROOT_PASSWORD=Mot de passe du compte root MySQL : 
set MYSQL_PWD=%ROOT_PASSWORD%

"%MYSQLDUMP%" -u root --databases mouton_boutique --routines --triggers --default-character-set=utf8mb4 > "sauvegardes\mouton_boutique_%HORODATAGE%.sql"
set ERREUR=%ERRORLEVEL%
set MYSQL_PWD=

if not "%ERREUR%"=="0" (
    echo [ERREUR] la sauvegarde a echoue.
    pause
    exit /b 1
)

echo [OK] sauvegarde creee : sauvegardes\mouton_boutique_%HORODATAGE%.sql
pause
