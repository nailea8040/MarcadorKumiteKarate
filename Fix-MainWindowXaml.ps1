# Script para limpiar MainWindow.xaml de caracteres inválidos

Write-Host "Limpiando MainWindow.xaml..." -ForegroundColor Yellow

$rutaArchivo = "C:\C#\Marcador\MainWindow.xaml"
$rutaBackup = "C:\C#\Marcador\MainWindow.xaml.backup"

# Hacer backup
if (Test-Path $rutaArchivo) {
    Copy-Item $rutaArchivo $rutaBackup -Force
    Write-Host "✓ Backup creado: MainWindow.xaml.backup" -ForegroundColor Green
}

# Leer contenido (intentando diferentes encodings)
try {
    $contenido = Get-Content $rutaArchivo -Raw -Encoding UTF8
    
    # Eliminar BOM si existe
    if ($contenido[0] -eq [char]0xFEFF) {
        $contenido = $contenido.Substring(1)
        Write-Host "✓ BOM eliminado" -ForegroundColor Green
    }
    
    # Eliminar caracteres de control excepto saltos de línea y tabulaciones
    $contenido = $contenido -replace "[^\x09\x0A\x0D\x20-\x7E\x80-\xFF]", ""
    
    # Asegurarse de que empiece con <Window
    if (-not $contenido.TrimStart().StartsWith("<Window")) {
        Write-Host "✗ ERROR: El archivo no empieza con <Window" -ForegroundColor Red
        Write-Host "Primeros caracteres:" -ForegroundColor Yellow
        Write-Host ($contenido.Substring(0, [Math]::Min(100, $contenido.Length)))
        exit 1
    }
    
    # Guardar con encoding UTF-8 sin BOM
    $utf8NoBom = New-Object System.Text.UTF8Encoding $false
    [System.IO.File]::WriteAllText($rutaArchivo, $contenido, $utf8NoBom)
    
    Write-Host "✓ Archivo limpiado y guardado correctamente" -ForegroundColor Green
    Write-Host ""
    Write-Host "Primeras líneas del archivo limpio:" -ForegroundColor Cyan
    Get-Content $rutaArchivo | Select-Object -First 5
    
} catch {
    Write-Host "✗ Error al limpiar el archivo: $_" -ForegroundColor Red
    
    # Restaurar backup si existe
    if (Test-Path $rutaBackup) {
        Copy-Item $rutaBackup $rutaArchivo -Force
        Write-Host "↩ Backup restaurado" -ForegroundColor Yellow
    }
}

Write-Host ""
Write-Host "Ahora intenta compilar de nuevo:" -ForegroundColor Cyan
Write-Host "dotnet publish KarateScoreboard.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true" -ForegroundColor Gray
