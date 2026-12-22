@echo off
chcp 65001 >nul
echo Restaurando SCRIPT.PAK original da Steam...
node "%~dp0install.mjs" restore
pause
