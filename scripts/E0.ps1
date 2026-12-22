param([switch]$Pruebas, [switch]$VisualStudio)
$ErrorActionPreference = 'Stop'
$mantener = $false
if ($VisualStudio -and $Pruebas) { throw 'Usá un modo por vez.' }
Set-Location (Join-Path $PSScriptRoot '..')
$nombre = 'telefonia-e0-' + [guid]::NewGuid().ToString('N')
if ($VisualStudio) {
    $nombre = 'telefonia-e0-visualstudio'
    $estado = docker ps -a --filter "name=^/$nombre$" --format '{{.State}}'
    if ($LASTEXITCODE -ne 0) { throw 'Iniciá Docker Desktop y volvé a ejecutar el script.' }
    if ($estado) {
        if ($estado -ne 'running') { throw "Revisá el estado de $nombre antes de continuar." }
        Write-Host 'MySQL de la demo ya está en ejecución. Podés iniciar Telefonia.API.'
        return
    }
}
$env:MYSQL_DATABASE = 'telefonia_e0'
$env:MYSQL_USER = 'telefonia'
$env:MYSQL_PASSWORD = [guid]::NewGuid().ToString('N')
$env:MYSQL_ROOT_PASSWORD = [guid]::NewGuid().ToString('N')
$bytes = New-Object byte[] 32
$generador = [Security.Cryptography.RandomNumberGenerator]::Create()
$generador.GetBytes($bytes)
$generador.Dispose()
$env:Jwt__Key = [Convert]::ToBase64String($bytes)
$env:InicializarDemo = 'true'
$env:DemoLocal__Administrador__Legajo = '0001'
$env:DemoLocal__Administrador__Nombre = 'Administrador Demo'
$env:DemoLocal__Administrador__Correo = 'admin@example.invalid'
$env:DemoLocal__Administrador__Clave = [guid]::NewGuid().ToString('N')
if ($Pruebas) { $env:Swagger__Habilitado = 'true' }
$env:ASPNETCORE_ENVIRONMENT = if ($Pruebas) { 'Testing' } else { 'Development' }
$contenedor = docker run --rm --detach --name $nombre -p "127.0.0.1::3306" -e MYSQL_DATABASE -e MYSQL_USER -e MYSQL_PASSWORD -e MYSQL_ROOT_PASSWORD mysql:8.4
if ($LASTEXITCODE -ne 0) { throw 'No se pudo iniciar MySQL aislado.' }
try {
    for ($i = 0; $i -lt 90; $i++) {
        docker exec $nombre mysqladmin ping --protocol=tcp --silent 2>$null | Out-Null
        if ($LASTEXITCODE -eq 0) { break }
        Start-Sleep -Seconds 1
    }
    if ($i -eq 90) { throw 'MySQL no respondió.' }
    $puertos = docker inspect --format '{{json .NetworkSettings.Ports}}' $nombre | ConvertFrom-Json
    $puerto = $puertos.'3306/tcp'[0].HostPort
    if ($puerto -notmatch '^[0-9]+$') { throw 'Puerto de MySQL inválido.' }
    $env:ConnectionStrings__Telefonia = "Server=127.0.0.1;Port=$puerto;Database=telefonia_e0;User ID=telefonia;Password=$env:MYSQL_PASSWORD;SslMode=Preferred;AllowPublicKeyRetrieval=True"
    if ($VisualStudio) {
        $archivo = 'src/Telefonia.API/appsettings.Local.json'
        $config = if (Test-Path $archivo) { Get-Content $archivo -Raw | ConvertFrom-Json -AsHashtable } else { @{} }
        if (!$config.ConnectionStrings) { $config.ConnectionStrings = @{} }
        if (!$config.Jwt) { $config.Jwt = @{} }
        if (!$config.DemoLocal) { $config.DemoLocal = @{} }
        if (!$config.DemoLocal.Administrador) { $config.DemoLocal.Administrador = @{} }
        $config.ConnectionStrings.Telefonia = $env:ConnectionStrings__Telefonia
        $config.Jwt.Key = $env:Jwt__Key
        $config.InicializarDemo = $true
        foreach ($campo in 'Legajo', 'Nombre', 'Correo', 'Clave') {
            if (!$config.DemoLocal.Administrador[$campo]) {
                $config.DemoLocal.Administrador[$campo] = [Environment]::GetEnvironmentVariable("DemoLocal__Administrador__$campo")
            }
        }
        $config | ConvertTo-Json -Depth 10 | Set-Content $archivo -Encoding UTF8
        $mantener = $true
        Write-Host 'MySQL listo. Iniciá Telefonia.API con F5 o dotnet run --project src/Telefonia.API.'
    } elseif ($Pruebas) {
        dotnet test Telefonia.slnx -c Release -v minimal
    } else {
        Write-Host 'Swagger en https://localhost:7284/swagger'
        $env:DemoLocal__Administrador__Clave = Read-Host 'Contraseña inicial del administrador de la demo (mínimo 12 caracteres)' -MaskInput
        dotnet run --project src/Telefonia.API --no-launch-profile -- --urls https://localhost:7284
    }
    if ($LASTEXITCODE -ne 0) { throw 'Falló la ejecución de E0.' }
} finally {
    if (!$mantener) { docker stop $contenedor | Out-Null }
}

