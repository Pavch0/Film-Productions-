@echo off
setlocal
cd /d "%~dp0"
set "LocalPreview=false"
echo FilmFlow - SQL
echo Open http://localhost:5187 when the server is listening.
dotnet run --project Web/FilmFlow.Web.csproj --launch-profile http
if errorlevel 1 pause
