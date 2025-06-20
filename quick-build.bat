@echo off
echo =====================================================
echo PharmaCollect Quick Build Script
echo =====================================================

echo 🛑 Çalışan işlemler durduruluyor...
taskkill /F /IM "PharmaCollectV1.UI.exe" >nul 2>&1
taskkill /F /IM "dotnet.exe" /FI "WINDOWTITLE eq *PharmaCollectV1*" >nul 2>&1

echo 🧹 Dosyalar temizleniyor...
for /d /r . %%d in (bin,obj) do @if exist "%%d" rd /s /q "%%d" >nul 2>&1

echo 📦 dotnet clean...
dotnet clean --verbosity quiet >nul 2>&1

echo 📦 dotnet restore...
dotnet restore --verbosity quiet

echo 🔨 dotnet build...
dotnet build --verbosity minimal

if %ERRORLEVEL% EQU 0 (
    echo ✅ Build başarılı!
    echo.
    set /p choice="Projeyi çalıştırmak istiyor musunuz? (Y/N): "
    if /i "%choice%"=="Y" (
        echo 🏃 Proje başlatılıyor...
        cd PharmaCollectV1.UI
        dotnet run
    )
) else (
    echo ❌ Build başarısız!
    pause
) 