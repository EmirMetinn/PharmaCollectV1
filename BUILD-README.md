# 🚀 PharmaCollect Build Scripts

Bu klasörde `.dll is being used by another process` hatalarını çözmek ve kesintisiz derleme yapmak için hazırlanmış scriptler bulunmaktadır.

## 📁 Dosyalar

| Dosya | Açıklama | Kullanım |
|-------|----------|----------|
| `clean-and-build.ps1` | **Ana script** - Kapsamlı temizlik ve derleme | `powershell -ExecutionPolicy Bypass -File clean-and-build.ps1` |
| `quick-build.bat` | **Hızlı script** - Basit temizlik ve derleme | `quick-build.bat` |
| `check-locks.ps1` | **Tanı script** - Dosya kilitlerini kontrol eder | `powershell -ExecutionPolicy Bypass -File check-locks.ps1` |

## 🔧 Ana Script Özellikleri (clean-and-build.ps1)

### ✅ Yaptığı İşlemler:
1. **🔍 İşlem Kontrolü** - Çalışan PharmaCollect ve dotnet işlemlerini bulur
2. **🛑 İşlem Durdurma** - Kullanıcı onayıyla işlemleri durdurur  
3. **🔒 Kilit Kontrolü** - Kilitli .dll dosyalarını tespit eder
4. **🧹 Dosya Temizliği** - bin, obj, .dll, .pdb, .cache dosyalarını siler
5. **📦 Cache Temizliği** - .NET NuGet cache'ini temizler
6. **🔨 Derleme** - dotnet clean → restore → build sırası
7. **📊 Rapor** - İşlem sonuçlarını renkli çıktıyla gösterir
8. **🏃 Çalıştırma** - İsteğe bağlı olarak projeyi başlatır

### 🎨 Çıktı Özellikleri:
- ✅ **Renkli çıktı** (Yeşil: Başarı, Kırmızı: Hata, Sarı: Uyarı)
- 📊 **Detaylı raporlama** (İşlem ID'leri, dosya boyutları)
- 🔍 **Akıllı tanı** (Hangi işlemin dosyayı kilitlediğini bulur)
- ⚡ **Hızlı işlem** (Gereksiz çıktıları gizler)

## 🚀 Hızlı Kullanım

### En Hızlı Çözüm:
```bash
# Batch dosyası ile (çift tıklayın)
quick-build.bat
```

### Kapsamlı Çözüm:
```powershell
# PowerShell ile (önerilen)
powershell -ExecutionPolicy Bypass -File clean-and-build.ps1
```

### Sadece Tanı:
```powershell
# Sorun tespiti için
powershell -ExecutionPolicy Bypass -File check-locks.ps1
```

## 🔧 Manuel Komutlar

Eğer scriptleri kullanamıyorsanız, manuel olarak şu komutları çalıştırabilirsiniz:

```powershell
# 1. İşlemleri durdur
Get-Process | Where-Object {$_.ProcessName -like "*PharmaCollect*"} | Stop-Process -Force

# 2. Dosyaları temizle  
Get-ChildItem -Path . -Recurse -Directory -Name "bin","obj" | Remove-Item -Recurse -Force

# 3. .NET cache temizle
dotnet nuget locals all --clear

# 4. Derleme
dotnet clean
dotnet restore  
dotnet build
```

## ⚠️ Sorun Giderme

### Hata: "ExecutionPolicy"
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

### Hata: "Access Denied"
- PowerShell'i **Yönetici olarak çalıştırın**
- Visual Studio'yu **tamamen kapatın**

### Hata: "Process cannot be terminated"
- **Task Manager** ile manuel olarak sonlandırın
- Bilgisayarı **yeniden başlatın**

### Hata: "File is still locked"
- `check-locks.ps1` ile hangi işlemin kilitlediğini bulun
- **Visual Studio** ve **IIS Express**'i kapatın
- **Windows Defender** taramasını durdurun

## 📝 Script Çıktı Örnekleri

### Başarılı Çalışma:
```
🚀 PharmaCollect Clean & Build Script Başlatılıyor...
🔍 1. Çalışan işlemler kontrol ediliyor...
✅ Çalışan işlem bulunamadı
🔒 2. Dosya kilitleri kontrol ediliyor...
✅ Kilitli dosya bulunamadı
🧹 3. Dosyalar temizleniyor...
✅ Temizlik tamamlandı
📦 6. dotnet restore çalıştırılıyor...
✅ dotnet restore tamamlandı
🔨 7. dotnet build çalıştırılıyor...
✅ Build başarılı!
🎉 Derleme başarıyla tamamlandı!
```

### Sorunlu Durum:
```
⚠️ Çalışan işlemler bulundu:
   - PID: 12345 | Name: PharmaCollectV1.UI | Path: C:\...\bin\Debug\...
🔒 Kilitli dosyalar bulundu:
   - C:\...\bin\Debug\PharmaCollectV1.Core.dll
Bu işlemleri durdurmak istiyor musunuz? (Y/N): Y
✅ İşlemler durduruldu
```

## 🎯 Kullanım Senaryoları

| Senaryo | Önerilen Script |
|---------|----------------|
| **Hızlı build** | `quick-build.bat` |
| **DLL kilidi sorunu** | `clean-and-build.ps1` |
| **Sorun tespiti** | `check-locks.ps1` |
| **Temiz kurulum** | `clean-and-build.ps1` |
| **CI/CD pipeline** | `clean-and-build.ps1` |

## 💡 İpuçları

- 🔄 **Düzenli kullanın**: Her geliştirme öncesi çalıştırın
- 💾 **Çalışmanızı kaydedin**: Script işlemleri durduracak
- ⚡ **Hızlı erişim**: Desktop'a kısayol oluşturun
- 🔍 **Sorun takibi**: `check-locks.ps1` ile düzenli kontrol yapın

## 🏆 Sonuç

Bu scriptler sayesinde:
- ✅ **%100 temiz derleme** garantisi
- ⚡ **Hızlı sorun çözümü** (30 saniyede)
- 🔍 **Akıllı tanı** (hangi işlem soruna neden oluyor)
- 📊 **Detaylı raporlama** (ne yapıldı, sonuç ne)

**Artık `.dll is being used by another process` hatası almayacaksınız!** 🎉 