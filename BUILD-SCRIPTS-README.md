# PharmaCollectV1 - Build ve Temizleme Scriptleri

Bu klasörde `.dll` kilitlenme sorunlarını çözmek ve kesintisiz derleme yapmak için hazırlanmış otomatik scriptler bulunmaktadır.

## 📋 **Mevcut Scriptler**

### 1. **build-clean.bat** (Önerilen)
**Windows Batch dosyası** - En basit ve hızlı kullanım

```bash
.\build-clean.bat
```

**Yaptığı işlemler:**
- ✅ Çalışan PharmaCollectV1.UI.exe işlemini durdurur
- ✅ Tüm bin/ ve obj/ klasörlerini temizler
- ✅ Cache dosyalarını siler (*.cache, *.tmp, *.temp)
- ✅ NuGet cache temizler
- ✅ `dotnet clean` çalıştırır
- ✅ `dotnet restore` çalıştırır
- ✅ `dotnet build` çalıştırır

### 2. **build-clean.ps1**
**PowerShell scripti** - Daha detaylı kontrol

```powershell
powershell -ExecutionPolicy Bypass -File ".\build-clean.ps1"
```

**Ek özellikler:**
- 🔍 Dosya kilitleri kontrolü
- 📊 Detaylı raporlama
- 🎨 Renkli çıktı

### 3. **analyze-locks.ps1**
**Dosya kilitlerini analiz eder** - Sorun giderme için

```powershell
# Sadece analiz
powershell -ExecutionPolicy Bypass -File ".\analyze-locks.ps1"

# Detaylı analiz
powershell -ExecutionPolicy Bypass -File ".\analyze-locks.ps1" -ShowAll

# Kilitli işlemleri durdur
powershell -ExecutionPolicy Bypass -File ".\analyze-locks.ps1" -KillProcesses
```

---

## 🚨 **Ne Zaman Kullanılır?**

### Bu hataları aldığınızda:
- ❌ `The process cannot access the file because it is being used by another process`
- ❌ `'PharmaCollectV1.UI.dll' is being used by another process`
- ❌ `Metadata file 'X.dll' could not be found`
- ❌ `Access to the path 'bin\Debug\...' is denied`

### Kullanım sırası:
1. **İlk deneme:** `.\build-clean.bat`
2. **Sorun devam ederse:** `.\analyze-locks.ps1 -KillProcesses`
3. **Tekrar dene:** `.\build-clean.bat`

---

## 📖 **Kullanım Örnekleri**

### Günlük Geliştirme
```bash
# Her gün başında
.\build-clean.bat

# Kod değişikliği sonrası
dotnet build

# Sorun olursa
.\build-clean.bat
```

### Sorun Giderme
```powershell
# Hangi dosyalar kilitli?
.\analyze-locks.ps1

# Detaylı bilgi
.\analyze-locks.ps1 -ShowAll

# Tüm işlemleri durdur ve temizle
.\analyze-locks.ps1 -KillProcesses
.\build-clean.bat
```

### CI/CD Pipeline
```bash
# Otomatik build için
.\build-clean.bat
if %ERRORLEVEL% neq 0 exit /b 1
dotnet test
```

---

## ⚙️ **Script Detayları**

### Temizlenen Klasörler:
```
PharmaCollectV1.UI\bin
PharmaCollectV1.UI\obj
PharmaCollectV1.BL\bin
PharmaCollectV1.BL\obj
PharmaCollectV1.Core\bin
PharmaCollectV1.Core\obj
PharmaCollectV1.DAL\bin
PharmaCollectV1.DAL\obj
PharmaCollectV1.Infrastructure\bin
PharmaCollectV1.Infrastructure\obj
```

### Durdurulan İşlemler:
- `PharmaCollectV1.UI.exe`
- İlgili `dotnet.exe` işlemleri
- `IISExpress.exe` (varsa)

### Temizlenen Cache'ler:
- NuGet package cache
- Temporary files (*.tmp, *.temp)
- Build cache (*.cache)

---

## 🔧 **Özelleştirme**

### Yeni klasör eklemek:
`build-clean.bat` dosyasında:
```batch
if exist "YeniProje\bin" rmdir /s /q "YeniProje\bin" 2>NUL
if exist "YeniProje\obj" rmdir /s /q "YeniProje\obj" 2>NUL
```

### Yeni işlem durdurmak:
```batch
taskkill /F /IM "YeniIslem.exe" >NUL 2>&1
```

---

## 🚀 **Performans İpuçları**

1. **Hızlı derleme için:**
   ```bash
   .\build-clean.bat
   dotnet build --no-restore
   ```

2. **Sadece temizleme:**
   ```bash
   dotnet clean
   ```

3. **Sadece restore:**
   ```bash
   dotnet restore
   ```

---

## 🛡️ **Güvenlik Notları**

- ⚠️ Scriptler `taskkill /F` kullanır (zorla durdurma)
- ⚠️ Tüm bin/obj klasörleri silinir
- ⚠️ Kaydedilmemiş değişiklikler kaybolabilir
- ✅ Kaynak kod dosyalarına dokunulmaz

---

## 📞 **Sorun Giderme**

### Script çalışmıyor:
1. PowerShell execution policy:
   ```powershell
   Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
   ```

2. Yönetici yetkisi gerekebilir
3. Antivirus yazılımı engelliyor olabilir

### Hâlâ .dll hatası alıyorum:
1. Visual Studio'yu kapatın
2. `.\analyze-locks.ps1 -ShowAll` çalıştırın
3. Hangi işlemin dosyayı kilitlediğini görün
4. O işlemi manuel olarak durdurun

---

## 📋 **Checklist**

Derleme sorunu yaşadığınızda:

- [ ] `.\build-clean.bat` çalıştırdım
- [ ] Visual Studio kapalı
- [ ] IIS Express durduruldu
- [ ] Antivirus geçici olarak devre dışı
- [ ] Yönetici yetkisiyle çalıştırdım
- [ ] `.\analyze-locks.ps1` ile kontrol ettim

---

**Son güncelleme:** $(Get-Date -Format "dd.MM.yyyy HH:mm")
**Proje:** PharmaCollectV1 ASP.NET Core 8 MVC 