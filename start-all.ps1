param(
    [switch]$WithDocker,
    [ValidateSet("http", "https")]
    [string]$Profile = "https"
)

$repoRoot = $PSScriptRoot

if ($WithDocker) {
    Write-Host "Starting Docker emulators (Azurite + Service Bus)..." -ForegroundColor Cyan
    docker compose -f (Join-Path $repoRoot "infrastructure\docker\docker-compose.yml") up -d
}

$services = @(
    @{ Name = "Catalog.API";  Path = "MonoToMicro-Modern\src\Services\Catalog\MonoToMicro.Catalog.API";   Url = if ($Profile -eq "https") { "https://localhost:7026/swagger" } else { "http://localhost:5141/swagger" } },
    @{ Name = "Ordering.API"; Path = "MonoToMicro-Modern\src\Services\Ordering\MonoToMicro.Ordering.API"; Url = if ($Profile -eq "https") { "https://localhost:7152/swagger" } else { "http://localhost:5246/swagger" } },
    @{ Name = "User.API";     Path = "MonoToMicro-Modern\src\Services\User\MonoToMicro.User.API";         Url = if ($Profile -eq "https") { "https://localhost:7072/swagger" } else { "http://localhost:5231/swagger" } },
    @{ Name = "Product.API";  Path = "MonoToMicro-Modern\src\Services\Product\MonoToMicro.Product.API";   Url = if ($Profile -eq "https") { "https://localhost:7400/swagger" } else { "http://localhost:5400/swagger" } }
)

foreach ($svc in $services) {
    $projectPath = Join-Path $repoRoot $svc.Path
    Write-Host "Starting $($svc.Name) -> $($svc.Url)" -ForegroundColor Green
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "Write-Host '=== $($svc.Name) ===' -ForegroundColor Cyan; dotnet run --project `"$projectPath`" --launch-profile $Profile"
}
