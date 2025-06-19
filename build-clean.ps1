#!/usr/bin/env pwsh
# PharmaCollectV1 - Otomatik Temizleme ve Derleme Scripti
# Bu script .dll kilitlenme sorunlarını çözer

Write-Host "PharmaCollectV1 - Otomatik Temizleme ve Derleme Baslatiliyor..." -ForegroundColor Cyan
Write-Host "=" * 60 -ForegroundColor Gray

# 1. Çalışan işlemleri kontrol et ve durdur
Write-Host "1. Calisan islemler kontrol ediliyor..." -ForegroundColor Yellow

$pharmaProcesses = Get-Process -Name "PharmaCollectV1.UI" -ErrorAction SilentlyContinue
$dotnetProcesses = Get-Process -Name "dotnet" -ErrorAction SilentlyContinue | Where-Object { $_.CommandLine -like "*PharmaCollectV1*" }

if ($pharmaProcesses) {
    Write-Host "⚠️  PharmaCollectV1.UI.exe çalışıyor. Durduruluyor..." -ForegroundColor Red
    $pharmaProcesses | Stop-Process -Force
    Start-Sleep -Seconds 2
    Write-Host "✅ PharmaCollectV1.UI.exe durduruldu." -ForegroundColor Green
}

if ($dotnetProcesses) {
    Write-Host "⚠️  İlgili dotnet işlemleri çalışıyor. Durduruluyor..." -ForegroundColor Red
    $dotnetProcesses | Stop-Process -Force
    Start-Sleep -Seconds 2
    Write-Host "✅ Dotnet işlemleri durduruldu." -ForegroundColor Green
}

# 2. Dosya kilitleri kontrol et
Write-Host "🔒 2. Dosya kilitleri kontrol ediliyor..." -ForegroundColor Yellow

function Test-FileLock {
    param([string]$Path)
    try {
        $file = [System.IO.File]::Open($Path, 'Open', 'ReadWrite', 'None')
        $file.Close()
        return $false
    }
    catch {
        return $true
    }
}

# 3. Klasörleri temizle
Write-Host "🗑️  3. Klasörler temizleniyor..." -ForegroundColor Yellow

$foldersToClean = @(
    "PharmaCollectV1.UI\bin",
    "PharmaCollectV1.UI\obj",
    "PharmaCollectV1.BL\bin",
    "PharmaCollectV1.BL\obj",
    "PharmaCollectV1.Core\bin",
    "PharmaCollectV1.Core\obj",
    "PharmaCollectV1.DAL\bin",
    "PharmaCollectV1.DAL\obj",
    "PharmaCollectV1.Infrastructure\bin",
    "PharmaCollectV1.Infrastructure\obj"
)

foreach ($folder in $foldersToClean) {
    if (Test-Path $folder) {
        try {
            Write-Host "   🗂️  $folder temizleniyor..." -ForegroundColor Gray
            Remove-Item -Path $folder -Recurse -Force -ErrorAction Stop
            Write-Host "   ✅ $folder temizlendi." -ForegroundColor Green
        }
        catch {
            Write-Host "   ⚠️  $folder temizlenemedi: $($_.Exception.Message)" -ForegroundColor Red
        }
    }
}

# 4. Cache dosyalarını temizle
Write-Host "🧹 4. Cache dosyaları temizleniyor..." -ForegroundColor Yellow

$cachePatterns = @(
    "**\*.cache",
    "**\*.tmp",
    "**\*.temp"
)

foreach ($pattern in $cachePatterns) {
    $files = Get-ChildItem -Path . -Filter $pattern -Recurse -ErrorAction SilentlyContinue
    foreach ($file in $files) {
        try {
            Remove-Item -Path $file.FullName -Force -ErrorAction Stop
            Write-Host "   🗑️  $($file.Name) silindi." -ForegroundColor Gray
        }
        catch {
            Write-Host "   ⚠️  $($file.Name) silinemedi." -ForegroundColor Red
        }
    }
}

# 5. NuGet cache temizle
Write-Host "📦 5. NuGet cache temizleniyor..." -ForegroundColor Yellow
try {
    & dotnet nuget locals all --clear
    Write-Host "✅ NuGet cache temizlendi." -ForegroundColor Green
}
catch {
    Write-Host "⚠️  NuGet cache temizlenemedi: $($_.Exception.Message)" -ForegroundColor Red
}

# 6. Dotnet clean
Write-Host "🧽 6. Dotnet clean çalıştırılıyor..." -ForegroundColor Yellow
try {
    & dotnet clean --verbosity quiet
    Write-Host "✅ Dotnet clean tamamlandı." -ForegroundColor Green
}
catch {
    Write-Host "⚠️  Dotnet clean hatası: $($_.Exception.Message)" -ForegroundColor Red
}

# 7. Restore
Write-Host "📥 7. Dotnet restore çalıştırılıyor..." -ForegroundColor Yellow
try {
    & dotnet restore --verbosity quiet
    Write-Host "✅ Dotnet restore tamamlandı." -ForegroundColor Green
}
catch {
    Write-Host "❌ Dotnet restore hatası: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# 8. Build
Write-Host "🔨 8. Dotnet build çalıştırılıyor..." -ForegroundColor Yellow
try {
    & dotnet build --no-restore --verbosity minimal
    Write-Host "✅ Dotnet build tamamlandı!" -ForegroundColor Green
}
catch {
    Write-Host "❌ Dotnet build hatası: $($_.Exception.Message)" -ForegroundColor Red
    
    # Hâlâ sorun varsa kilitli dosyaları göster
    Write-Host "🔍 Kilitli dosyalar araştırılıyor..." -ForegroundColor Yellow
    
    $dllFiles = Get-ChildItem -Path . -Filter "*.dll" -Recurse -ErrorAction SilentlyContinue
    foreach ($dll in $dllFiles) {
        if (Test-FileLock -Path $dll.FullName) {
            Write-Host "🔒 Kilitli dosya: $($dll.FullName)" -ForegroundColor Red
        }
    }
    
    exit 1
}

# 9. Sonuç
Write-Host "=" * 60 -ForegroundColor Gray
Write-Host "🎉 Temizleme ve derleme başarıyla tamamlandı!" -ForegroundColor Green
Write-Host "📋 Özet:" -ForegroundColor Cyan
Write-Host "   ✅ İşlemler durduruldu" -ForegroundColor Green
Write-Host "   ✅ Dosyalar temizlendi" -ForegroundColor Green  
Write-Host "   ✅ Cache temizlendi" -ForegroundColor Green
Write-Host "   ✅ Proje derlendi" -ForegroundColor Green
Write-Host ""
Write-Host "Artik 'dotnet run --project PharmaCollectV1.UI' ile calistirabilirsiniz!" -ForegroundColor Cyan 