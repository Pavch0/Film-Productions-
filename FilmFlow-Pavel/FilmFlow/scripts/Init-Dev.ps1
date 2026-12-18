<#
  FilmFlow - подготовка на средата за разработка.

  Пускане от папката на решението (където е FilmFlow.sln):
      powershell -ExecutionPolicy Bypass -File .\scripts\Init-Dev.ps1 -ResetDatabase

  -ResetDatabase  изтрива базата FilmFlow и я създава наново (нужно първия път,
                  защото старата структура е без Identity таблици).
#>
param([switch]$ResetDatabase)

$ErrorActionPreference = 'Continue'
Set-Location (Split-Path $PSScriptRoot -Parent)

function Step([string]$Text) { Write-Host ""; Write-Host "==> $Text" -ForegroundColor Cyan }

# ---------------------------------------------------------------- .env
Step '1/5 Конфигурация (.env)'
if (-not (Test-Path '.env')) {
    Copy-Item '.env.example' '.env'
    Write-Warning 'Създадох .env. Отвори го, задай сложна парола в MSSQL_SA_PASSWORD и пусни скрипта отново.'
    return
}

$settings = @{}
foreach ($line in Get-Content '.env') {
    if ($line -match '^\s*([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(.*?)\s*$') { $settings[$Matches[1]] = $Matches[2] }
}
$saPassword = $settings['MSSQL_SA_PASSWORD']
if ([string]::IsNullOrWhiteSpace($saPassword)) { throw 'Задай MSSQL_SA_PASSWORD в .env' }
$demoPassword = $settings['DEMO_PASSWORD']
if ([string]::IsNullOrWhiteSpace($demoPassword)) { $demoPassword = 'Demo#Pass123' }

# ---------------------------------------------------------------- Docker
Step '2/5 SQL Server в Docker'
docker compose up -d
if ($LASTEXITCODE -ne 0) { throw 'Docker не стартира контейнера. Провери, че Docker Desktop работи.' }

# ---------------------------------------------------------------- User Secrets
Step '3/5 User Secrets (низ за връзка и парола за демо акаунтите)'
$web = 'Web/FilmFlow.Web.csproj'
$connection = "Server=localhost,1433;Database=FilmFlow;User Id=sa;Password=$saPassword;TrustServerCertificate=True"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" $connection --project $web | Out-Null
dotnet user-secrets set "Seed:DemoPassword" $demoPassword --project $web | Out-Null

# ---------------------------------------------------------------- EF Core
Step '4/5 Миграции'
dotnet ef --version | Out-Null
if ($LASTEXITCODE -ne 0) { dotnet tool install --global dotnet-ef --version 9.0.10 }

Write-Host 'Изчакване на SQL Server...'
Start-Sleep -Seconds 15

if ($ResetDatabase) {
    dotnet ef database drop --force -p Data -s Web
}

if (-not (Test-Path 'Data/Migrations')) {
    dotnet ef migrations add InitialCreate -p Data -s Web
    if ($LASTEXITCODE -ne 0) { throw 'Миграцията не се създаде. Копирай съобщението за грешка.' }
}

$updated = $false
for ($i = 1; $i -le 5 -and -not $updated; $i++) {
    dotnet ef database update -p Data -s Web
    if ($LASTEXITCODE -eq 0) { $updated = $true }
    else { Write-Host "Опит $i от 5 не успя, изчаквам..."; Start-Sleep -Seconds 10 }
}
if (-not $updated) { throw 'Базата не се обнови. Провери "docker ps" и паролата в .env.' }

# ---------------------------------------------------------------- Клиент
Step '5/5 Клиент (npm install)'
if (Test-Path 'client/package.json') {
    Push-Location client
    npm install --no-audit --no-fund
    Pop-Location
}

Write-Host ""
Write-Host "Готово." -ForegroundColor Green
Write-Host "Стартиране (два терминала):"
Write-Host "  1) dotnet run --project Web/FilmFlow.Web.csproj"
Write-Host "  2) cd client; npm run dev      -> http://localhost:5173"
Write-Host "Демо акаунти (парола: $demoPassword): admin@filmflow.local, producer@filmflow.local, crew@filmflow.local"
