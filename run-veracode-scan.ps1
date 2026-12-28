[CmdletBinding()]
param (
    [string]$ApiId = "",
    [string]$ApiKey = "",
    [switch]$SkipBuild,
    [string]$FailOnSeverity = ""
)

$ErrorActionPreference = "Stop"
$WorkspaceRoot = $PSScriptRoot
if (-not $WorkspaceRoot) { $WorkspaceRoot = Get-Location }

Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host "     VERACODE PIPELINE SCAN - ANALISIS SAST LOCAL         " -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan

# 1. Cargar Credenciales desde .env
$envFile = Join-Path $WorkspaceRoot ".env"

if (-not $ApiId -and (Test-Path $envFile)) {
    Get-Content $envFile | ForEach-Object {
        $line = $_.Trim()
        if ($line -and -not $line.StartsWith("#") -and $line.Contains("=")) {
            $parts = $line.Split("=", 2)
            $k = $parts[0].Trim()
            $v = $parts[1].Trim()
            if ($k -eq "VERACODE_API_ID" -and -not $ApiId) { $ApiId = $v }
            if ($k -eq "VERACODE_API_KEY" -and -not $ApiKey) { $ApiKey = $v }
        }
    }
}

if (-not $ApiId -and $env:VERACODE_API_ID) { $ApiId = $env:VERACODE_API_ID }
if (-not $ApiKey -and $env:VERACODE_API_KEY) { $ApiKey = $env:VERACODE_API_KEY }

if (-not $ApiId -or -not $ApiKey -or $ApiId -eq "tu_api_id_aqui" -or $ApiKey -eq "tu_api_secret_key_aqui") {
    Write-Host "`n[!] ATENCION: Credenciales de Veracode no encontradas o incompletas." -ForegroundColor Yellow
    Write-Host "Por favor edita el archivo .env en la raiz del proyecto y coloca tus credenciales:" -ForegroundColor Gray
    Write-Host "   VERACODE_API_ID=tu_api_id" -ForegroundColor White
    Write-Host "   VERACODE_API_KEY=tu_api_secret_key" -ForegroundColor White
    Write-Host "`nO ejecutalo con parametros: .\run-veracode-scan.ps1 -ApiId TU_ID -ApiKey TU_KEY" -ForegroundColor Gray
    exit 1
}

Write-Host "[1/5] Credenciales detectadas correctamente." -ForegroundColor Green

# 2. Verificar Java y Herramienta Veracode
$javaCmd = Get-Command java -ErrorAction SilentlyContinue
if (-not $javaCmd) {
    Write-Host "[!] ERROR: Java no fue detectado en el PATH. Se requiere Java 8+ para ejecutar Veracode." -ForegroundColor Red
    exit 1
}
Write-Host "[2/5] Entorno Java verificado: $($javaCmd.Source)" -ForegroundColor Green

$veracodeDir = Join-Path $WorkspaceRoot ".veracode"
if (-not (Test-Path $veracodeDir)) {
    New-Item -ItemType Directory -Path $veracodeDir -Force | Out-Null
}

$jarPath = Join-Path $veracodeDir "pipeline-scan.jar"
if (-not (Test-Path $jarPath)) {
    Write-Host "Descargando la herramienta oficial pipeline-scan de Veracode..." -ForegroundColor Yellow
    $zipDownload = Join-Path $veracodeDir "pipeline-scan-LATEST.zip"
    Invoke-WebRequest -Uri "https://downloads.veracode.com/securityscan/pipeline-scan-LATEST.zip" -OutFile $zipDownload -UseBasicParsing
    Expand-Archive -Path $zipDownload -DestinationPath $veracodeDir -Force
}

# 3. Compilacion de la Solucion
if (-not $SkipBuild) {
    Write-Host "[3/5] Compilando Prepago.sln en modo Release..." -ForegroundColor Yellow
    $buildOutput = & dotnet build (Join-Path $WorkspaceRoot "Prepago.sln") -c Release /clp:ErrorsOnly 2>&1
    if ($LASTEXITCODE -ne 0) {
        Write-Host "[!] Error en la compilacion de la solucion:" -ForegroundColor Red
        $buildOutput | ForEach-Object { Write-Host $_ -ForegroundColor Red }
        exit 1
    }
    Write-Host "Compilacion completada exitosamente." -ForegroundColor Green
} else {
    Write-Host "[3/5] Omitiendo compilacion (-SkipBuild especificado)." -ForegroundColor Gray
}

# 4. Empaquetado de Binarios (.dll + .pdb)
Write-Host "[4/5] Empaquetando binarios para analisis Veracode..." -ForegroundColor Yellow
$stagingDir = Join-Path $veracodeDir "staging"
if (Test-Path $stagingDir) { Remove-Item $stagingDir -Recurse -Force }
New-Item -ItemType Directory -Path $stagingDir -Force | Out-Null

$prepagoPath = Join-Path $WorkspaceRoot "Prepago"
$binaries = Get-ChildItem -Path $prepagoPath -Recurse -Include *.dll,*.pdb | Where-Object {
    $_.FullName -like "*bin\Release*" -and
    $_.FullName -notlike "*Test*" -and
    $_.FullName -notlike "*NUnit*" -and
    $_.FullName -notlike "*xunit*" -and
    $_.FullName -notlike "*testhost*"
}

Write-Host "   -> Se encontraron $($binaries.Count) ensamblados y simbolos (.dll / .pdb)." -ForegroundColor Gray

foreach ($file in $binaries) {
    $relPath = $file.FullName.Substring($prepagoPath.Length + 1)
    $destFile = Join-Path $stagingDir $relPath
    $destFolder = Split-Path $destFile -Parent
    if (-not (Test-Path $destFolder)) { New-Item -ItemType Directory -Path $destFolder -Force | Out-Null }
    Copy-Item $file.FullName -Destination $destFile -Force
}

$zipTarget = Join-Path $veracodeDir "DOTNET_Servicios_Prepago.zip"
if (Test-Path $zipTarget) { Remove-Item $zipTarget -Force }
Compress-Archive -Path "$stagingDir\*" -DestinationPath $zipTarget -Force
Remove-Item $stagingDir -Recurse -Force

$zipSizeMb = [math]::Round(((Get-Item $zipTarget).Length / 1MB), 2)
Write-Host "   -> Archivo preparado: $zipTarget ($zipSizeMb MB)" -ForegroundColor Green

# 5. Ejecucion del Escaneo
Write-Host "[5/5] Iniciando escaneo con motor Veracode (Pipeline Scan)..." -ForegroundColor Cyan
Write-Host "      Esto puede tomar de 1 a 4 minutos dependiendo del servicio..." -ForegroundColor Gray

$resultsJson = Join-Path $veracodeDir "results.json"
$resultsTxt = Join-Path $veracodeDir "results.txt"
$filteredJson = Join-Path $veracodeDir "filtered_results.json"

$scanArgs = @(
    "-jar", $jarPath,
    "-vid", $ApiId,
    "-vkey", $ApiKey,
    "-f", $zipTarget,
    "--project_name", "DOTNET_Servicios_Prepago",
    "--issue_details", "true",
    "--summary_output", "true",
    "-jf", "results.json",
    "-sf", "results.txt",
    "-fjf", "filtered_results.json"
)

$currentBranch = (git rev-parse --abbrev-ref HEAD 2>$null)
if ($currentBranch) {
    Write-Host "   -> Rama detectada: $currentBranch" -ForegroundColor Gray
    $scanArgs += @("--project_ref", $currentBranch)
}

if ($FailOnSeverity) {
    $scanArgs += @("-fs", $FailOnSeverity)
}

$ErrorActionPreference = "Continue"
& java $scanArgs
$scanExitCode = $LASTEXITCODE
$ErrorActionPreference = "Stop"

# Mover resultados generados a la carpeta .veracode si estan en la raiz
if (Test-Path "results.json") { Move-Item -Path "results.json" -Destination $resultsJson -Force }
if (Test-Path "results.txt") { Move-Item -Path "results.txt" -Destination $resultsTxt -Force }
if (Test-Path "filtered_results.json") { Move-Item -Path "filtered_results.json" -Destination $filteredJson -Force }

# 6. Procesar y Mostrar Resumen
Write-Host "`n==========================================================" -ForegroundColor Cyan
Write-Host "               RESUMEN DE VULNERABILIDADES               " -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan

if (Test-Path $resultsJson) {
    try {
        $data = Get-Content $resultsJson -Raw | ConvertFrom-Json
        $findings = $data.findings
        $count = if ($findings) { $findings.Count } else { 0 }

        Write-Host "Total de hallazgos detectados: $count" -ForegroundColor $(if ($count -eq 0) { "Green" } else { "Yellow" })

        if ($count -gt 0) {
            $groupedBySev = $findings | Group-Object -Property severity
            foreach ($g in ($groupedBySev | Sort-Object { [int]$_.Name } -Descending)) {
                $sevLabel = switch ($g.Name) {
                    5 { "Very High (Critica)" }
                    4 { "High (Alta)" }
                    3 { "Medium (Media)" }
                    2 { "Low (Baja)" }
                    1 { "Very Low" }
                    default { "Informational ($($g.Name))" }
                }
                $sevColor = switch ($g.Name) {
                    5 { "Red" }
                    4 { "Red" }
                    3 { "Yellow" }
                    default { "Gray" }
                }
                Write-Host " - Severidad $sevLabel : $($g.Count)" -ForegroundColor $sevColor
            }

            Write-Host "`nPrincipales CWE encontrados:" -ForegroundColor White
            $groupedByCwe = $findings | Group-Object -Property cwe_id
            foreach ($c in ($groupedByCwe | Sort-Object Count -Descending | Select-Object -First 10)) {
                $firstItem = $c.Group[0]
                Write-Host "   [CWE-$($c.Name)] $($firstItem.issue_type) ($($c.Count) instancias)" -ForegroundColor Yellow
            }

            Write-Host "`nEl reporte detallado se guardo en: $resultsJson" -ForegroundColor Cyan
        } else {
            Write-Host "No se encontraron vulnerabilidades en la politica analizada." -ForegroundColor Green
        }
    } catch {
        Write-Host "Resultados generados pero no se pudo parsear el JSON completo: $_" -ForegroundColor Yellow
    }
} else {
    Write-Host "No se genero results.json. Revisa los mensajes de error superiores." -ForegroundColor Red
}

exit $scanExitCode
