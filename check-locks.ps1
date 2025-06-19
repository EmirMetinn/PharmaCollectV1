# =====================================================
# PharmaCollect File Lock Checker
# =====================================================

Write-Host "🔍 Dosya Kilitleri Kontrol Ediliyor..." -ForegroundColor Cyan

# 1. Çalışan işlemleri kontrol et
Write-Host "`n📋 Çalışan .NET işlemleri:" -ForegroundColor Yellow
$processes = Get-Process | Where-Object {
    $_.ProcessName -like "*dotnet*" -or 
    $_.ProcessName -like "*PharmaCollect*" -or
    $_.ProcessName -like "*ServiceHub*"
} | Select-Object Id, ProcessName, @{Name="Memory(MB)";Expression={[math]::Round($_.WorkingSet64/1MB,2)}}, StartTime

if ($processes) {
    $processes | Format-Table -AutoSize
} else {
    Write-Host "✅ İlgili işlem bulunamadı" -ForegroundColor Green
}

# 2. Kilitli DLL dosyalarını kontrol et
Write-Host "`n🔒 Kilitli DLL Dosyaları:" -ForegroundColor Yellow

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

$dllFiles = Get-ChildItem -Path . -Recurse -Filter "*.dll" -ErrorAction SilentlyContinue | 
    Where-Object { $_.FullName -like "*bin*" -or $_.FullName -like "*obj*" }

$lockedFiles = @()
foreach ($dll in $dllFiles) {
    if (Test-FileLocked -Path $dll.FullName) {
        $lockedFiles += [PSCustomObject]@{
            File = $dll.Name
            Path = $dll.FullName
            Size = [math]::Round($dll.Length/1KB,2)
            LastWrite = $dll.LastWriteTime
        }
    }
}

if ($lockedFiles.Count -gt 0) {
    Write-Host "❌ $($lockedFiles.Count) kilitli dosya bulundu:" -ForegroundColor Red
    $lockedFiles | Format-Table -AutoSize
    
    # OpenFiles komutu ile detay (Windows Pro/Enterprise)
    try {
        $openFiles = & openfiles /query /fo csv 2>$null | ConvertFrom-Csv
        if ($openFiles) {
            Write-Host "`n📂 Açık dosyalar (OpenFiles):" -ForegroundColor Yellow
            $relevantFiles = $openFiles | Where-Object { $_."Open File (Path\executable)" -like "*PharmaCollect*" }
            if ($relevantFiles) {
                $relevantFiles | Select-Object "Hostname", "ID", "Accessed By", "Type", "Open File (Path\executable)" | Format-Table -AutoSize
            } else {
                Write-Host "✅ PharmaCollect ile ilgili açık dosya bulunamadı" -ForegroundColor Green
            }
        }
    }
    catch {
        Write-Host "⚠️  OpenFiles komutu kullanılamıyor (yönetici yetkisi gerekebilir)" -ForegroundColor Yellow
    }
} else {
    Write-Host "✅ Kilitli DLL dosyası bulunamadı" -ForegroundColor Green
}

# 3. Bin/Obj klasör boyutları
Write-Host "`n📁 Bin/Obj Klasör Boyutları:" -ForegroundColor Yellow
$binObjFolders = Get-ChildItem -Path . -Recurse -Directory | Where-Object { $_.Name -eq "bin" -or $_.Name -eq "obj" }

if ($binObjFolders) {
    foreach ($folder in $binObjFolders) {
        try {
            $size = (Get-ChildItem -Path $folder.FullName -Recurse -File | Measure-Object -Property Length -Sum).Sum
            $sizeMB = [math]::Round($size/1MB,2)
            Write-Host "📂 $($folder.FullName): $sizeMB MB" -ForegroundColor Gray
        }
        catch {
            Write-Host "📂 $($folder.FullName): Erişim hatası" -ForegroundColor Red
        }
    }
} else {
    Write-Host "✅ Bin/Obj klasörü bulunamadı" -ForegroundColor Green
}

# 4. Öneriler
Write-Host "`n💡 ÖNERİLER:" -ForegroundColor Cyan
if ($processes) {
    Write-Host "1. Çalışan işlemleri durdurun: Stop-Process -Name 'ProcessName' -Force" -ForegroundColor Yellow
}
if ($lockedFiles.Count -gt 0) {
    Write-Host "2. Visual Studio'yu kapatın ve tekrar açın" -ForegroundColor Yellow
    Write-Host "3. Bilgisayarı yeniden başlatın" -ForegroundColor Yellow
}
Write-Host "4. clean-and-build.ps1 scriptini çalıştırın" -ForegroundColor Yellow

Write-Host "`n✨ Kontrol tamamlandı!" -ForegroundColor Green 