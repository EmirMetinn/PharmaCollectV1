#!/usr/bin/env pwsh
# PharmaCollectV1 - Dosya Kilitlerini Analiz Et
# Bu script hangi işlemlerin dosyaları kilitlediğini gösterir

param(
    [switch]$ShowAll,
    [switch]$KillProcesses
)

Write-Host "🔍 PharmaCollectV1 - Dosya Kilitleri Analizi" -ForegroundColor Cyan
Write-Host "=" * 50 -ForegroundColor Gray

# Handle.exe varsa kullan (Sysinternals)
$handlePath = Get-Command "handle.exe" -ErrorAction SilentlyContinue
$hasHandle = $null -ne $handlePath

if (-not $hasHandle) {
    Write-Host "⚠️  Handle.exe bulunamadı. Temel analiz yapılacak." -ForegroundColor Yellow
    Write-Host "💡 Daha detaylı analiz için Sysinternals Handle.exe indirin:" -ForegroundColor Cyan
    Write-Host "   https://docs.microsoft.com/en-us/sysinternals/downloads/handle" -ForegroundColor Cyan
    Write-Host ""
}

# 1. Çalışan işlemleri listele
Write-Host "📋 1. Çalışan .NET işlemleri:" -ForegroundColor Yellow

$dotnetProcesses = Get-Process | Where-Object { 
    $_.ProcessName -like "*dotnet*" -or 
    $_.ProcessName -like "*PharmaCollectV1*" -or
    $_.ProcessName -like "*IISExpress*" -or
    $_.ProcessName -like "*w3wp*"
}

if ($dotnetProcesses) {
    foreach ($proc in $dotnetProcesses) {
        $memoryMB = [math]::Round($proc.WorkingSet64 / 1MB, 2)
        Write-Host "   🔴 PID: $($proc.Id) | $($proc.ProcessName) | $($memoryMB) MB" -ForegroundColor Red
        
        if ($ShowAll) {
            try {
                $modules = $proc.Modules | Where-Object { $_.ModuleName -like "*PharmaCollect*" }
                foreach ($module in $modules) {
                    Write-Host "      📄 $($module.FileName)" -ForegroundColor Gray
                }
            }
            catch {
                Write-Host "      ⚠️  Module bilgisi alınamadı" -ForegroundColor Yellow
            }
        }
    }
} else {
    Write-Host "   ✅ İlgili işlem bulunamadı." -ForegroundColor Green
}

# 2. DLL dosyalarını kontrol et
Write-Host ""
Write-Host "📂 2. Proje DLL dosyaları kontrol ediliyor:" -ForegroundColor Yellow

$projectDlls = @(
    "PharmaCollectV1.UI\bin\Debug\net9.0\PharmaCollectV1.UI.dll",
    "PharmaCollectV1.BL\bin\Debug\net9.0\PharmaCollectV1.BL.dll",
    "PharmaCollectV1.Core\bin\Debug\net9.0\PharmaCollectV1.Core.dll",
    "PharmaCollectV1.DAL\bin\Debug\net9.0\PharmaCollectV1.DAL.dll",
    "PharmaCollectV1.Infrastructure\bin\Debug\net9.0\PharmaCollectV1.Infrastructure.dll"
)

function Test-FileLock {
    param([string]$Path)
    if (-not (Test-Path $Path)) {
        return @{ IsLocked = $false; Reason = "Dosya bulunamadı" }
    }
    
    try {
        $file = [System.IO.File]::Open($Path, 'Open', 'ReadWrite', 'None')
        $file.Close()
        return @{ IsLocked = $false; Reason = "Serbest" }
    }
    catch {
        return @{ IsLocked = $true; Reason = $_.Exception.Message }
    }
}

foreach ($dll in $projectDlls) {
    $result = Test-FileLock -Path $dll
    if ($result.IsLocked) {
        Write-Host "   🔒 KILITLI: $dll" -ForegroundColor Red
        Write-Host "      Sebep: $($result.Reason)" -ForegroundColor Gray
        
        # Handle.exe ile detaylı analiz
        if ($hasHandle) {
            try {
                $handleOutput = & handle.exe -p $dll 2>$null
                if ($handleOutput) {
                    Write-Host "      Kullanan işlemler:" -ForegroundColor Yellow
                    $handleOutput | ForEach-Object {
                        if ($_ -match "^\s*(\w+\.exe)\s+pid:\s*(\d+)") {
                            Write-Host "        🔴 $($matches[1]) (PID: $($matches[2]))" -ForegroundColor Red
                        }
                    }
                }
            }
            catch {
                Write-Host "      ⚠️  Handle analizi başarısız" -ForegroundColor Yellow
            }
        }
    } else {
        Write-Host "   ✅ SERBEST: $dll" -ForegroundColor Green
    }
}

# 3. Port kontrolü
Write-Host ""
Write-Host "🌐 3. Port kullanımı kontrol ediliyor:" -ForegroundColor Yellow

$commonPorts = @(5000, 5001, 5142, 7000, 7001, 8080, 8443)
foreach ($port in $commonPorts) {
    try {
        $connections = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue
        if ($connections) {
            foreach ($conn in $connections) {
                $process = Get-Process -Id $conn.OwningProcess -ErrorAction SilentlyContinue
                if ($process) {
                    Write-Host "   🔴 Port $port: $($process.ProcessName) (PID: $($process.Id))" -ForegroundColor Red
                }
            }
        }
    }
    catch {
        # Port kullanımda değil
    }
}

# 4. IIS Express kontrol
Write-Host ""
Write-Host "🌍 4. IIS Express kontrol ediliyor:" -ForegroundColor Yellow

$iisProcesses = Get-Process -Name "iisexpress" -ErrorAction SilentlyContinue
if ($iisProcesses) {
    foreach ($iis in $iisProcesses) {
        Write-Host "   🔴 IIS Express çalışıyor (PID: $($iis.Id))" -ForegroundColor Red
    }
} else {
    Write-Host "   ✅ IIS Express çalışmıyor." -ForegroundColor Green
}

# 5. İşlemleri durdur (isteğe bağlı)
if ($KillProcesses) {
    Write-Host ""
    Write-Host "💀 5. İşlemler durduruluyor..." -ForegroundColor Red
    
    # PharmaCollectV1 işlemleri
    Get-Process -Name "*PharmaCollectV1*" -ErrorAction SilentlyContinue | ForEach-Object {
        Write-Host "   🔪 $($_.ProcessName) (PID: $($_.Id)) durduruluyor..." -ForegroundColor Red
        Stop-Process -Id $_.Id -Force -ErrorAction SilentlyContinue
    }
    
    # İlgili dotnet işlemleri
    Get-Process -Name "dotnet" -ErrorAction SilentlyContinue | Where-Object { 
        $_.CommandLine -like "*PharmaCollectV1*" 
    } | ForEach-Object {
        Write-Host "   🔪 dotnet (PID: $($_.Id)) durduruluyor..." -ForegroundColor Red
        Stop-Process -Id $_.Id -Force -ErrorAction SilentlyContinue
    }
    
    # IIS Express
    Get-Process -Name "iisexpress" -ErrorAction SilentlyContinue | ForEach-Object {
        Write-Host "   🔪 IIS Express (PID: $($_.Id)) durduruluyor..." -ForegroundColor Red
        Stop-Process -Id $_.Id -Force -ErrorAction SilentlyContinue
    }
    
    Start-Sleep -Seconds 3
    Write-Host "   ✅ İşlemler durduruldu." -ForegroundColor Green
}

# 6. Öneriler
Write-Host ""
Write-Host "💡 6. Öneriler:" -ForegroundColor Cyan
Write-Host "   • Kilitli dosyalar varsa: .\analyze-locks.ps1 -KillProcesses" -ForegroundColor White
Write-Host "   • Detaylı analiz için: .\analyze-locks.ps1 -ShowAll" -ForegroundColor White
Write-Host "   • Temizleme ve derleme: .\build-clean.ps1" -ForegroundColor White
Write-Host "   • Sadece batch ile: .\build-clean.bat" -ForegroundColor White

Write-Host ""
Write-Host "=" * 50 -ForegroundColor Gray 