@echo off
chcp 65001 > nul
setlocal

set MYSQL=C:\wamp64\bin\mysql\mysql8.0.31\bin\mysql.exe
if not exist "%MYSQL%" for %%f in (C:\wamp64\bin\mysql\*\bin\mysql.exe) do set MYSQL=%%~f
if not exist "%MYSQL%" set MYSQL=mysql.exe

echo ==========================================================
echo   Mouton Boutique - installation de la base de donnees
echo ==========================================================
echo.
echo Base    : mouton_boutique (MySQL local, WAMP)
echo Scripts : sql\mouton_boutique.sql puis sql\comptes_mysql.sql
echo.
echo ATTENTION : sql\mouton_boutique.sql recree les tables de la base
echo (schema, routines, triggers, jeu de demonstration, comptes clients
echo et comptes d'administration). Les donnees deja saisies seront
echo remplacees : lancez sauvegarde.bat avant si necessaire.
echo.

if not exist "%~dp0sql\mouton_boutique.sql" (
    echo [ERREUR] dossier sql introuvable.
    echo Lancez ce script depuis la racine du projet.
    pause
    exit /b 1
)

set /p ROOT_PASSWORD=Mot de passe du compte root MySQL : 
set MYSQL_PWD=%ROOT_PASSWORD%

rem --- La base doit exister avant l'import du schema ---
"%MYSQL%" -u root -e "CREATE DATABASE IF NOT EXISTS mouton_boutique CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;"
if errorlevel 1 goto :Echec

call :Executer mouton_boutique.sql mouton_boutique || goto :Echec
call :Executer comptes_mysql.sql || goto :Echec

set MYSQL_PWD=
echo.
echo Base mouton_boutique installee.
echo Comptes MySQL : mouton_admin et mouton_vendeur (sql\comptes_mysql.sql).
echo Pensez a saisir au moins un compte administrateur au premier lancement.
pause
exit /b 0

:Echec
set MYSQL_PWD=
echo.
echo Installation interrompue.
pause
exit /b 1

:Executer
rem %1 = fichier SQL, %2 = base a selectionner (facultatif)
echo.
echo --- sql\%~1 ---
"%MYSQL%" -u root --default-character-set=utf8mb4 %2 < "%~dp0sql\%~1"
if errorlevel 1 (
    echo [ERREUR] echec du script sql\%~1
    exit /b 1
)
echo [OK] sql\%~1
exit /b 0
