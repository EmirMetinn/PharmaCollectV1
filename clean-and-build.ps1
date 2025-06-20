# =====================================================
# PharmaCollect Clean & Build Script
# =====================================================
# Bu script .dll kilitlenme sorunlarını çözer ve temiz derleme yapar

Write-Host "🚀 PharmaCollect Clean & Build Script Başlatılıyor..." -ForegroundColor Green
Write-Host "=====================================================" -ForegroundColor Cyan

# 1. ÇALIŞAN İŞLEMLERİ DURDUR
Write-Host "🔍 1. Çalışan işlemler kontrol ediliyor..." -ForegroundColor Yellow

$runningProcesses = Get-Process | Where-Object {
    $_.ProcessName -like "*PharmaCollect*" -or 
    ($_.ProcessName -eq "dotnet" -and $_.Path -like "*PharmaCollectV1*")
}

if ($runningProcesses) {
    Write-Host "⚠️  Çalışan işlemler bulundu:" -ForegroundColor Red
    $runningProcesses | ForEach-Object {
        Write-Host "   - PID: $($_.Id) | Name: $($_.ProcessName) | Path: $($_.Path)" -ForegroundColor Red
    }
    
    $response = Read-Host "Bu işlemleri durdurmak istiyor musunuz? (Y/N)"
    if ($response -eq "Y" -or $response -eq "y") {
        $runningProcesses | ForEach-Object {
            try {
                Write-Host "🛑 Durdurulıyor: $($_.ProcessName) (PID: $($_.Id))" -ForegroundColor Yellow
                Stop-Process -Id $_.Id -Force
                Start-Sleep -Seconds 1
            }
            catch {
                Write-Host "❌ İşlem durdurulamadı: $($_.ProcessName)" -ForegroundColor Red
            }
        }
        Write-Host "✅ İşlemler durduruldu" -ForegroundColor Green
    }
    else {
        Write-Host "⚠️  İşlemler devam ediyor. Build hatası alabilirsiniz!" -ForegroundColor Red
    }
}
else {
    Write-Host "✅ Çalışan işlem bulunamadı" -ForegroundColor Green
}

# 2. DOSYA KİLİTLERİNİ KONTROL ET
Write-Host "`n🔒 2. Dosya kilitleri kontrol ediliyor..." -ForegroundColor Yellow

function Test-FileLocked {
    param([string]$Path)
    try {
        $file = [System.IO.File]::Open($Path, 'Open', 'Write')
        $file.Close()
        return $false
    }
    catch {
        return $true
    }
}

$lockedFiles = @()
$dllFiles = Get-ChildItem -Path . -Recurse -Filter "*.dll" | Where-Object { $_.FullName -like "*bin*" }

foreach ($dll in $dllFiles) {
    if (Test-FileLocked -Path $dll.FullName) {
        $lockedFiles += $dll.FullName
    }
}

if ($lockedFiles.Count -gt 0) {
    Write-Host "🔒 Kilitli dosyalar bulundu:" -ForegroundColor Red
    $lockedFiles | ForEach-Object { Write-Host "   - $_" -ForegroundColor Red }
    
    # Handle kullanarak kimin kilitlediğini bul (eğer handle.exe varsa)
    if (Get-Command "handle.exe" -ErrorAction SilentlyContinue) {
        Write-Host "`n🔍 Dosyaları kimlerin kullandığını kontrol ediliyor..." -ForegroundColor Yellow
        $lockedFiles | ForEach-Object {
            $handleOutput = & handle.exe $_ 2>$null
            if ($handleOutput) {
                Write-Host "Dosya: $_" -ForegroundColor Cyan
                Write-Host $handleOutput -ForegroundColor Gray
            }
        }
    }
}
else {
    Write-Host "✅ Kilitli dosya bulunamadı" -ForegroundColor Green
}

# 3. DOSYALARI TEMİZLE
Write-Host "`n🧹 3. Dosyalar temizleniyor..." -ForegroundColor Yellow

$foldersToClean = @("bin", "obj")
$filesToClean = @("*.dll", "*.pdb", "*.cache", "*.tmp")

# Klasörleri temizle
foreach ($folder in $foldersToClean) {
    $folders = Get-ChildItem -Path . -Recurse -Directory -Name $folder -ErrorAction SilentlyContinue
    foreach ($folderPath in $folders) {
        try {
            Write-Host "🗑️  Temizleniyor: $folderPath" -ForegroundColor Gray
            Remove-Item -Path $folderPath -Recurse -Force -ErrorAction SilentlyContinue
        }
        catch {
            Write-Host "⚠️  Temizlenemedi: $folderPath - $($_.Exception.Message)" -ForegroundColor Red
        }
    }
}

# Dosyaları temizle
foreach ($filePattern in $filesToClean) {
    $files = Get-ChildItem -Path . -Recurse -File -Name $filePattern -ErrorAction SilentlyContinue
    foreach ($file in $files) {
        try {
            Remove-Item -Path $file -Force -ErrorAction SilentlyContinue
        }
        catch {
            Write-Host "⚠️  Dosya silinemedi: $file" -ForegroundColor Red
        }
    }
}

Write-Host "✅ Temizlik tamamlandı" -ForegroundColor Green

# 4. .NET CACHE TEMİZLE
Write-Host "`n🧹 4. .NET cache temizleniyor..." -ForegroundColor Yellow
try {
    & dotnet nuget locals all --clear
    Write-Host "✅ .NET cache temizlendi" -ForegroundColor Green
}
catch {
    Write-Host "⚠️  .NET cache temizlenemedi" -ForegroundColor Red
}

# 5. DOTNET CLEAN
Write-Host "`n🧹 5. dotnet clean çalıştırılıyor..." -ForegroundColor Yellow
try {
    & dotnet clean --verbosity quiet
    Write-Host "✅ dotnet clean tamamlandı" -ForegroundColor Green
}
catch {
    Write-Host "❌ dotnet clean başarısız" -ForegroundColor Red
}

# 6. RESTORE
Write-Host "`n📦 6. dotnet restore çalıştırılıyor..." -ForegroundColor Yellow
try {
    & dotnet restore --verbosity quiet
    Write-Host "✅ dotnet restore tamamlandı" -ForegroundColor Green
}
catch {
    Write-Host "❌ dotnet restore başarısız" -ForegroundColor Red
    exit 1
}

# 7. BUILD
Write-Host "`n🔨 7. dotnet build çalıştırılıyor..." -ForegroundColor Yellow
try {
    $buildResult = & dotnet build --verbosity minimal 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Build başarılı!" -ForegroundColor Green
        
        # Sadece error ve warning sayısını göster
        $errors = ($buildResult | Select-String "error").Count
        $warnings = ($buildResult | Select-String "warning").Count
        
        if ($warnings -gt 0) {
            Write-Host "⚠️  $warnings warning bulundu" -ForegroundColor Yellow
        }
        if ($errors -gt 0) {
            Write-Host "❌ $errors error bulundu" -ForegroundColor Red
        }
        
        Write-Host "`n🎉 Derleme başarıyla tamamlandı!" -ForegroundColor Green
    }
    else {
        Write-Host "❌ Build başarısız!" -ForegroundColor Red
        Write-Host $buildResult -ForegroundColor Red
        exit 1
    }
}
catch {
    Write-Host "❌ Build sırasında hata: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# 8. ÖZET
Write-Host "`n📊 ÖZET" -ForegroundColor Cyan
Write-Host "=====================================================" -ForegroundColor Cyan
Write-Host "✅ İşlemler durduruldu" -ForegroundColor Green
Write-Host "✅ Dosyalar temizlendi" -ForegroundColor Green  
Write-Host "✅ Cache temizlendi" -ForegroundColor Green
Write-Host "✅ Restore tamamlandı" -ForegroundColor Green
Write-Host "✅ Build başarılı" -ForegroundColor Green
Write-Host "`n🚀 Proje hazır!" -ForegroundColor Green

# 9. RUN SEÇENEĞI
$runChoice = Read-Host "`nProjeyi çalıştırmak istiyor musunuz? (Y/N)"
if ($runChoice -eq "Y" -or $runChoice -eq "y") {
    Write-Host "`n🏃 Proje başlatılıyor..." -ForegroundColor Green
    Set-Location "PharmaCollectV1.UI"
    & dotnet run
} 