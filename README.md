# 🛍️ E-Ticaret Fiyat Karşılaştırma ve Tahmin Sistemi

Bu proje, Türkiye'nin önde gelen e-ticaret sitelerinden (HepsiBurada, Trendyol, n11) ürün verilerini toplayarak fiyat karşılaştırması yapan ve gelecekteki fiyat değişimlerini tahmin eden kapsamlı bir sistemdir.

## 📋 İçindekiler

- [Özellikler](#-özellikler)
- [Proje Yapısı](#-proje-yapısı)
- [Kurulum](#-kurulum)
- [Kullanım](#-kullanım)
- [Teknolojiler](#-teknolojiler)
- [Ekran Görüntüleri](#-ekran-görüntüleri)
- [Lisans](#-lisans)

## ✨ Özellikler

### 🕷️ Web Scraping
- **Otomatik Veri Toplama**: Selenium WebDriver kullanarak e-ticaret sitelerinden ürün bilgilerini otomatik olarak çeker
- **Çoklu Site Desteği**: HepsiBurada, Trendyol ve n11 platformlarından veri toplama
- **Kategori Bazlı**: Telefon, Laptop, Tablet gibi farklı kategorilerde ürün tarama
- **Detaylı Bilgi**: Marka, model, fiyat, renk, hafıza, stok durumu gibi detaylı ürün bilgileri

### 💻 Web Uygulaması
- **ASP.NET Core MVC**: Modern ve responsive web arayüzü
- **Fiyat Karşılaştırma**: Aynı ürünün farklı sitelerdeki fiyatlarını karşılaştırma
- **Gelişmiş Filtreleme**: Marka, model, hafıza, renk gibi kriterlere göre filtreleme
- **Sıralama**: Fiyata, tarihe göre sıralama
- **Sayfalama**: Büyük veri setleri için sayfalama desteği

### 📊 Fiyat Tahmini
- **ARIMA Modeli**: Zaman serisi analizi ile fiyat tahmini
- **Grafiksel Görselleştirme**: Geçmiş ve tahmin edilen fiyatları görselleştirme
- **Otomatik Güncelleme**: Güncel fiyat verileriyle model eğitimi

### 🗄️ Veritabanı
- **SQL Server**: Güvenli ve ölçeklenebilir veri saklama
- **Fiyat Geçmişi**: Ürün fiyatlarının zaman içindeki değişimini takip etme
- **İlişkisel Yapı**: Normalize edilmiş veritabanı tasarımı

## 📁 Proje Yapısı

```
PriceComparisonSystem/
│
├── WebScraping/              # Veri toplama scriptleri
│   ├── HepsiBurada/         # HepsiBurada scraping
│   ├── Trendyol/            # Trendyol scraping
│   └── N11/                 # n11 scraping
│
├── WebApplication/           # ASP.NET Core MVC uygulaması
│   ├── Controllers/         # Controller sınıfları
│   ├── Models/              # Veri modelleri
│   ├── Views/               # Razor view'ları
│   ├── wwwroot/             # Statik dosyalar
│   └── Program.cs           # Uygulama giriş noktası
│
├── PricePrediction/          # Fiyat tahmini modelleri
│   ├── main.py             # Ana tahmin scripti
│   ├── model_egit.py       # Model eğitimi
│   ├── tahmin_yap.py       # Tahmin yapma
│   ├── veri_isleme.py      # Veri işleme
│   └── grafik_ciz.py       # Grafik oluşturma
│
├── Database/                # Veritabanı dosyaları
│   └── create_database.sql # Veritabanı şeması
│
└── Documentation/           # Dokümantasyon
    └── UI_Design/          # UI tasarım görselleri
```

## 🚀 Kurulum

### Gereksinimler

#### Python (Web Scraping & Fiyat Tahmini)
- Python 3.8+
- Gerekli paketler:
```bash
pip install selenium pandas numpy matplotlib statsmodels scipy pyodbc
```

#### .NET (Web Uygulaması)
- .NET 6.0 SDK
- Visual Studio 2022 veya Visual Studio Code

#### Veritabanı
- SQL Server 2019 veya üzeri
- SQL Server Management Studio (SSMS)

### Adımlar

1. **Repository'yi klonlayın**
```bash
git clone https://github.com/kullaniciadi/PriceComparisonSystem.git
cd PriceComparisonSystem
```

2. **Veritabanını oluşturun**
- SQL Server Management Studio'yu açın
- `Database/create_database.sql` dosyasını çalıştırın

3. **Python bağımlılıklarını yükleyin**
```bash
pip install -r requirements.txt
```

4. **ChromeDriver'ı yükleyin**
- ChromeDriver'ı [buradan](https://chromedriver.chromium.org/) indirin
- WebScraping klasörlerine yerleştirin

5. **Web uygulamasını çalıştırın**
```bash
cd WebApplication
dotnet restore
dotnet run
```

## 💡 Kullanım

### Web Scraping

#### HepsiBurada'dan veri çekme
```bash
cd WebScraping/HepsiBurada
python hepsiBurada.py
```

#### Trendyol'dan veri çekme
```bash
cd WebScraping/Trendyol
python trendyolLaptop.py
```

### Fiyat Tahmini

```bash
cd PricePrediction
python main.py
```

### Web Uygulaması

1. Uygulamayı başlatın: `dotnet run`
2. Tarayıcıda açın: `https://localhost:5001`
3. Kategorilerden birini seçin (iPhone, Android, Laptop, Tablet)
4. İstediğiniz filtreleri uygulayın
5. Ürünleri karşılaştırın

## 🛠️ Teknolojiler

### Backend
- **ASP.NET Core 6.0**: Web framework
- **SQL Server**: Veritabanı
- **Python 3.8+**: Veri toplama ve analiz

### Frontend
- **Razor Pages**: View engine
- **Bootstrap 5**: CSS framework
- **JavaScript**: İnteraktivite

### Veri Toplama
- **Selenium WebDriver**: Web scraping
- **ChromeDriver**: Tarayıcı otomasyonu

### Veri Analizi
- **Pandas**: Veri işleme
- **NumPy**: Sayısal hesaplamalar
- **Statsmodels**: ARIMA modeli
- **Matplotlib**: Grafik oluşturma

## 📸 Ekran Görüntüleri

### Ana Sayfa ve Kategoriler

![Header Kısmındaki Bölümler](Documentation/UI_Design/header%20kısmındaki%20bölümler.png)
*Ana sayfa header ve navigasyon menüsü*

![Kategoriler Listesi](Documentation/UI_Design/kategoriler%20listesi.png)
*Ürün kategorileri (iPhone, Android, Laptop, Tablet)*

### Ürün Kartı ve Filtreleme

![Ürün Kartı](Documentation/UI_Design/ürün%20kart.png)
*Ürün kartı tasarımı*

![Marka Filtre](Documentation/UI_Design/marka%20filtre.png)
*Marka filtreleme seçenekleri*

![Model Filtre](Documentation/UI_Design/model%20filtre.png)
*Model filtreleme*

![Depolama Filtre](Documentation/UI_Design/depolama%20filtre.png)
*Depolama kapasitesi filtreleme*

![Mağaza Filtre](Documentation/UI_Design/mağaza%20filtre.png)
*Mağaza filtreleme seçenekleri*

![Fiyat Aralığı](Documentation/UI_Design/fiyat%20aralığı.png)
*Fiyat aralığı filtreleme*

### Ürün Arama Sonrası

![Ürün Arama Sonrası - Marka](Documentation/UI_Design/ürün%20aratıldıktan%20sonra/marka%20filtre.png)
*Ürün arama sonrası marka filtreleri*

![Ürün Arama Sonrası - Model](Documentation/UI_Design/ürün%20aratıldıktan%20sonra/model%20filtre.png)
*Ürün arama sonrası model filtreleri*

![Ürün Arama Sonrası - Depolama](Documentation/UI_Design/ürün%20aratıldıktan%20sonra/depolama%20filtre.png)
*Ürün arama sonrası depolama filtreleri*

![Ürün Arama Sonrası - Mağaza](Documentation/UI_Design/ürün%20aratıldıktan%20sonra/mağaza%20filtre.png)
*Ürün arama sonrası mağaza filtreleri*

![Ürün Arama Sonrası - Fiyat](Documentation/UI_Design/ürün%20aratıldıktan%20sonra/fiyat%20aralığı.png)
*Ürün arama sonrası fiyat filtreleri*

### Ürün Detay Sayfası

![Ürün Bilgileri](Documentation/UI_Design/ürün%20kartına%20basıldıktan%20sonra/ürün%20bilgileri.png)
*Detaylı ürün bilgileri*

![En Uygun Fiyatlar](Documentation/UI_Design/ürün%20kartına%20basıldıktan%20sonra/en%20uygundan%20pahalıya%205%20mağaza.png)
*Farklı sitelerdeki fiyat karşılaştırması*

![Fiyat Tahmin Tablosu](Documentation/UI_Design/ürün%20kartına%20basıldıktan%20sonra/fiyat%20tahmin%20tablosu%20ve%20buna%20bağlı%20işlemler.png)
*Fiyat tahmin grafiği ve analiz*

## 🔧 Yapılandırma

### Veritabanı Bağlantısı

`WebApplication/appsettings.json` dosyasında veritabanı bağlantı string'ini güncelleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=trendyol;Trusted_Connection=True;"
  }
}
```

### Scraping Ayarları

Her scraping scriptinde veritabanı bağlantı bilgilerini güncelleyin:

```python
conn = pyodbc.connect(
    "Driver={SQL Server};"
    "Server=YOUR_SERVER;"
    "Database=Proje;"
    "Trusted_Connection=yes;"
)
```

## 📝 Lisans

Bu proje MIT lisansı altında lisanslanmıştır. Detaylar için `LICENSE` dosyasına bakın.

## 👨‍💻 Geliştirici

- **Celil Furkan KURT** - [GitHub Profili](https://github.com/furkankurt17)

## 🙏 Teşekkürler

- Selenium topluluğu
- ASP.NET Core ekibi
- Python veri bilimi topluluğu

---

⭐ Bu projeyi beğendiyseniz yıldız vermeyi unutmayın!

