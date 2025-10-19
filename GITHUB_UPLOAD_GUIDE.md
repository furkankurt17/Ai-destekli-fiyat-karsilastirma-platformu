# 🚀 GitHub'a Yükleme Rehberi

## Adım 1: GitHub'da Repository Oluştur

1. **GitHub'a git**: https://github.com
2. Sağ üstteki **"+"** butonuna tıkla
3. **"New repository"** seç
4. Şu bilgileri gir:

```
Repository name: E-Commerce-Price-Comparison-System
Description: E-Ticaret sitelerinden ürün verilerini toplayan, karşılaştıran ve fiyat tahmini yapan kapsamlı sistem (HepsiBurada, Trendyol, n11)
Visibility: Public (önerilen) veya Private
```

⚠️ **ÖNEMLİ**: 
- ✅ "Add a README file" seçme (zaten var)
- ✅ "Add .gitignore" seçme (zaten var)
- ✅ "Choose a license" seçme (zaten var)

5. **"Create repository"** butonuna tıkla

## Adım 2: Komutları Çalıştır

### PowerShell'i Aç
1. Windows tuşuna bas
2. "PowerShell" yaz
3. **"Run as Administrator"** seç

### Proje Klasörüne Git
```powershell
cd C:\Users\Furka\Desktop\BitirmePROJESİ\PriceComparisonSystem
```

### Git Komutlarını Çalıştır

```powershell
# Git'i başlat
git init

# Tüm dosyaları ekle
git add .

# İlk commit'i yap
git commit -m "Initial commit: E-Ticaret Fiyat Karşılaştırma ve Tahmin Sistemi"

# Ana branch'i ayarla
git branch -M main

# GitHub repository'yi ekle (KULLANICI_ADINIZ'ı değiştir)
git remote add origin https://github.com/KULLANICI_ADINIZ/E-Commerce-Price-Comparison-System.git

# GitHub'a yükle
git push -u origin main
```

### Eğer "KULLANICI_ADINIZ" ne ise?
1. GitHub profil sayfana git
2. URL'de görünen isim kullanıcı adın
3. Örnek: `https://github.com/furkan123` → kullanıcı adı: `furkan123`

## Adım 3: Repository Ayarları

GitHub'da repository'ni aç ve şunları yap:

### Topics Ekle (Sağ üstte "About" bölümünde)
```
web-scraping
price-comparison
e-commerce
asp-net-core
python
machine-learning
arima
selenium
sql-server
bitirme-projesi
```

### Description Güncelle
```
🛍️ E-Ticaret Fiyat Karşılaştırma ve Tahmin Sistemi

HepsiBurada, Trendyol ve n11 sitelerinden ürün verilerini otomatik olarak toplayan, karşılaştıran ve ARIMA modeli ile fiyat tahmini yapan kapsamlı bir sistem.

✨ Özellikler:
• Web Scraping (Selenium)
• ASP.NET Core MVC Web Uygulaması
• Fiyat Tahmini (ARIMA Model)
• SQL Server Veritabanı
• Responsive Tasarım
```

### Website (Varsa)
```
https://your-website.com
```

## Adım 4: README'yi Kişiselleştir

`README.md` dosyasını aç ve şu kısımları değiştir:

### 1. Başlık (zaten iyi)
```markdown
# 🛍️ E-Ticaret Fiyat Karşılaştırma ve Tahmin Sistemi
```

### 2. Repository Linklerini Güncelle
```markdown
git clone https://github.com/KULLANICI_ADINIZ/E-Commerce-Price-Comparison-System.git
```

### 3. Geliştirici Bilgisi
```markdown
## 👨‍💻 Geliştirici

- **Adınız**: [GitHub Profiliniz](https://github.com/KULLANICI_ADINIZ)
```

## Adım 5: İlk Release Oluştur

1. Repository sayfasında **"Releases"** linkine tıkla
2. **"Create a new release"** butonuna tıkla
3. Şu bilgileri gir:

```
Tag version: v1.0.0
Release title: 🎉 İlk Sürüm - E-Ticaret Fiyat Karşılaştırma Sistemi
Description:

## 🎊 İlk Sürüm!

E-Ticaret Fiyat Karşılaştırma ve Tahmin Sistemi'nin ilk sürümü!

### ✨ Özellikler
- Web Scraping (HepsiBurada, Trendyol, n11)
- ASP.NET Core MVC Web Uygulaması
- ARIMA tabanlı fiyat tahmini
- SQL Server veritabanı
- Responsive tasarım
- Gelişmiş filtreleme ve sıralama

### 📦 İçerik
- 11 Python scraping scripti
- ASP.NET Core MVC uygulaması
- Fiyat tahmin modülleri
- Kapsamlı dokümantasyon
- SQL veritabanı şeması

### 🚀 Kurulum
Detaylı kurulum için INSTALLATION_GUIDE.md dosyasına bakın.

### 📚 Dokümantasyon
- README.md - Proje ana sayfası
- INSTALLATION_GUIDE.md - Kurulum rehberi
- USAGE_GUIDE.md - Kullanım kılavuzu
- CONTRIBUTING.md - Katkı rehberi
```

4. **"Publish release"** butonuna tıkla

## Adım 6: Özellikler Ekle (Opsiyonel)

### GitHub Pages (Website Oluştur)
1. Settings → Pages
2. Source: Deploy from a branch
3. Branch: main
4. Folder: / (root)
5. Save

### Issues Template Ekle
1. Settings → Issues → Set up templates
2. Bug report ve Feature request ekle

### Pull Request Template Ekle
1. Settings → General → Pull requests
2. "Add template" butonuna tıkla

## ✅ Tamamlandı!

Artık projeniz GitHub'da! 🎉

### Projenizi Paylaşın
```
https://github.com/KULLANICI_ADINIZ/E-Commerce-Price-Comparison-System
```

### LinkedIn'de Paylaş
```
🎓 Bitirme Projem: E-Ticaret Fiyat Karşılaştırma ve Tahmin Sistemi

HepsiBurada, Trendyol ve n11 sitelerinden ürün verilerini otomatik olarak toplayan, karşılaştıran ve ARIMA modeli ile fiyat tahmini yapan kapsamlı bir sistem geliştirdim.

✨ Teknolojiler:
• Python (Selenium, Pandas, Statsmodels)
• ASP.NET Core MVC
• SQL Server
• Machine Learning (ARIMA)

🔗 GitHub: [link]
```

---

## 🆘 Sorun Giderme

### "fatal: not a git repository"
```powershell
cd C:\Users\Furka\Desktop\BitirmePROJESİ\PriceComparisonSystem
git init
```

### "git: command not found"
Git'i yükle: https://git-scm.com/download/win

### "Authentication failed"
```powershell
git config --global user.name "Adınız"
git config --global user.email "email@example.com"
```

### "remote origin already exists"
```powershell
git remote remove origin
git remote add origin https://github.com/KULLANICI_ADINIZ/E-Commerce-Price-Comparison-System.git
```

### "Permission denied"
GitHub'da Personal Access Token oluştur ve kullan.

---

**Başarılar! 🚀**

