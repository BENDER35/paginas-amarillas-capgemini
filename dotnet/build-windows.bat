@echo off
REM ============================================================
REM  Paginas Amarillas de la empresa Capgemini (Windows / .NET)
REM  Compila un unico .exe autocontenido para Windows x64.
REM  Requiere el SDK de .NET 8 o superior:
REM  https://dotnet.microsoft.com/es-es/download/dotnet/8.0
REM ============================================================
cd /d "%~dp0"
echo Compilando PaginasAmarillasCapgemini (.NET 8, win-x64, autocontenido)...
dotnet publish PaginasAmarillasCapgemini\PaginasAmarillasCapgemini.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
if errorlevel 1 (
  echo.
  echo ERROR: la compilacion fallo. Revise que tiene instalado el SDK de .NET 8+.
  pause
  exit /b 1
)
echo.
echo Compilado correctamente.
echo Ejecutable:  publish\PaginasAmarillasCapgemini.exe
echo Prueba rapida:
echo   publish\PaginasAmarillasCapgemini.exe --buscar madrid
echo   publish\PaginasAmarillasCapgemini.exe --probar
echo.
pause
