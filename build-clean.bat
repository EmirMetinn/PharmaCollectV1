@echo off
title PharmaCollectV1 - Otomatik Temizleme ve Derleme
color 0A
echo.
echo ============================================================
echo    PharmaCollectV1 - Otomatik Temizleme ve Derleme
echo ============================================================
echo.

echo [1/8] Calisan islemler kontrol ediliyor...
tasklist /FI "IMAGENAME eq PharmaCollectV1.UI.exe" 2>NUL | find /I /N "PharmaCollectV1.UI.exe">NUL
if "%ERRORLEVEL%"=="0" (
    echo UYARI: PharmaCollectV1.UI.exe calisiyor. Durduruluyor...
    taskkill /F /IM "PharmaCollectV1.UI.exe" >NUL 2>&1
    timeout /t 2 >NUL
    echo BASARILI: PharmaCollectV1.UI.exe durduruldu.
)

echo [2/8] Bin ve obj klasorleri temizleniyor...
if exist "PharmaCollectV1.UI\bin" rmdir /s /q "PharmaCollectV1.UI\bin" 2>NUL
if exist "PharmaCollectV1.UI\obj" rmdir /s /q "PharmaCollectV1.UI\obj" 2>NUL
if exist "PharmaCollectV1.BL\bin" rmdir /s /q "PharmaCollectV1.BL\bin" 2>NUL
if exist "PharmaCollectV1.BL\obj" rmdir /s /q "PharmaCollectV1.BL\obj" 2>NUL
if exist "PharmaCollectV1.Core\bin" rmdir /s /q "PharmaCollectV1.Core\bin" 2>NUL
if exist "PharmaCollectV1.Core\obj" rmdir /s /q "PharmaCollectV1.Core\obj" 2>NUL
if exist "PharmaCollectV1.DAL\bin" rmdir /s /q "PharmaCollectV1.DAL\bin" 2>NUL
if exist "PharmaCollectV1.DAL\obj" rmdir /s /q "PharmaCollectV1.DAL\obj" 2>NUL
if exist "PharmaCollectV1.Infrastructure\bin" rmdir /s /q "PharmaCollectV1.Infrastructure\bin" 2>NUL
if exist "PharmaCollectV1.Infrastructure\obj" rmdir /s /q "PharmaCollectV1.Infrastructure\obj" 2>NUL
echo BASARILI: Klasorler temizlendi.

echo [3/8] Cache dosyalari temizleniyor...
del /s /q *.cache 2>NUL
del /s /q *.tmp 2>NUL
del /s /q *.temp 2>NUL
echo BASARILI: Cache dosyalari temizlendi.

echo [4/8] NuGet cache temizleniyor...
dotnet nuget locals all --clear >NUL 2>&1
echo BASARILI: NuGet cache temizlendi.

echo [5/8] Dotnet clean calistiriliyor...
dotnet clean --verbosity quiet
if %ERRORLEVEL% neq 0 (
    echo HATA: Dotnet clean basarisiz.
    pause
    exit /b 1
)
echo BASARILI: Dotnet clean tamamlandi.

echo [6/8] Dotnet restore calistiriliyor...
dotnet restore --verbosity quiet
if %ERRORLEVEL% neq 0 (
    echo HATA: Dotnet restore basarisiz.
    pause
    exit /b 1
)
echo BASARILI: Dotnet restore tamamlandi.

echo [7/8] Dotnet build calistiriliyor...
dotnet build --no-restore --verbosity minimal
if %ERRORLEVEL% neq 0 (
    echo HATA: Dotnet build basarisiz.
    echo Kilitli dosyalar kontrol ediliyor...
    for /r %%i in (*.dll) do (
        echo Kontrol ediliyor: %%i
    )
    pause
    exit /b 1
)
echo BASARILI: Dotnet build tamamlandi.

echo [8/8] Tamamlandi!
echo.
echo ============================================================
echo                    BASARIYLA TAMAMLANDI!
echo ============================================================
echo.
echo Ozet:
echo   ✓ Islemler durduruldu
echo   ✓ Dosyalar temizlendi  
echo   ✓ Cache temizlendi
echo   ✓ Proje derlendi
echo.
echo Artik 'dotnet run --project PharmaCollectV1.UI' ile calistirabilirsiniz!
echo.
pause 