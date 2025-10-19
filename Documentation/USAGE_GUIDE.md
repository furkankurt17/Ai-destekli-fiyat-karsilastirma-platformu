# Kullanım Rehberi

Bu rehber, PriceComparisonSystem projesinin nasıl kullanılacağını detaylı olarak açıklar.

## 📋 İçindekiler

- [Web Scraping](#-web-scraping)
- [Web Uygulaması](#-web-uygulaması)
- [Fiyat Tahmini](#-fiyat-tahmini)
- [İpuçları ve Püf Noktaları](#-ipuçları-ve-püf-noktaları)

## 🕷️ Web Scraping

### HepsiBurada'dan Veri Çekme

#### iPhone Ürünleri
```bash
cd WebScraping/HepsiBurada
python hepsiBurada.py
```

**Script Özellikleri**:
- 200 ürün çeker
- Sayfa başına 20 ürün
- Otomatik fiyat güncelleme
- Stok durumu kontrolü

**Çıktı**:
```
1. Marka: Apple, Model: iPhone 16, Yeni Fiyat: 45000, Eski Fiyat: 47000, Satıcı: HepsiBurada, Renk: Mavi, Kapasite: 128 GB
2. Marka: Apple, Model: iPhone 15, Yeni Fiyat: 38000, Eski Fiyat: 40000, Satıcı: HepsiBurada, Renk: Siyah, Kapasite: 256 GB
...
```

#### Android Telefonlar
```bash
python hepsiBuradaAndroıd.py
```

#### Laptop
```bash
python hepsiBuradaLaptop.py
```

#### Tablet
```bash
python hepsiBuradaTablet.py
```

### Trendyol'dan Veri Çekme

```bash
cd WebScraping/Trendyol
python trendyolLaptop.py
```

### n11'den Veri Çekme

```bash
cd WebScraping/N11
python n11Laptop.py
```

### Scraping Parametrelerini Ayarlama

Script içinde şu parametreleri değiştirebilirsiniz:

```python
# Kaç ürün çekilecek
max_urun_sayisi = 200  # İstediğiniz sayıyı girin

# Başlangıç sayfası
current_page = 1  # Hangi sayfadan başlanacak

# Bekleme süreleri
time.sleep(2)  # Saniye cinsinden
```

### Otomatik Scraping (Zamanlanmış Görev)

#### Windows (Task Scheduler)

1. Task Scheduler'ı açın
2. "Create Basic Task" seçin
3. İsim: "Daily Scraping"
4. Trigger: Daily, 06:00
5. Action: Start a program
6. Program: `python`
7. Arguments: `C:\path\to\hepsiBurada.py`

#### Linux/macOS (Cron)

```bash
# Crontab'ı düzenle
crontab -e

# Her gün saat 06:00'da çalıştır
0 6 * * * cd /path/to/WebScraping/HepsiBurada && python hepsiBurada.py
```

## 💻 Web Uygulaması

### Uygulamayı Başlatma

```bash
cd WebApplication
dotnet run
```

Tarayıcıda açın: `https://localhost:5001`

### Ana Sayfa

Ana sayfada şunları göreceksiniz:
- **Header**: Logo ve navigasyon menüsü
- **Kategoriler**: iPhone, Android, Laptop, Tablet
- **Ürün Listesi**: Grid görünümünde ürünler

### Kategori Seçimi

1. Üst menüden bir kategori seçin
2. Örnek: "iPhone" tıklayın
3. O kategorideki tüm ürünler görüntülenir

### Filtreleme

#### Marka Filtresi
1. Sol panelde "Marka" bölümünü bulun
2. İstediğiniz markaları seçin
3. "Filtrele" butonuna tıklayın

#### Model Filtresi
1. "Model" arama kutusuna yazın
2. Örnek: "iPhone 16"
3. Otomatik filtreleme yapılır

#### Hafıza Filtresi
1. "Hafıza" seçeneklerinden birini seçin
2. Örnek: "128 GB"
3. Sadece o hafızadaki ürünler gösterilir

#### Renk Filtresi
1. "Renk" seçeneklerinden birini seçin
2. Örnek: "Mavi"
3. Sadece o renkteki ürünler gösterilir

### Sıralama

Ürünleri farklı kriterlere göre sıralayabilirsiniz:

- **Fiyat (Artan)**: En ucuzdan en pahalıya
- **Fiyat (Azalan)**: En pahalıdan en ucuza
- **Tarih**: En yeni güncellemeler

**Nasıl Yapılır**:
1. Sayfanın üst kısmında sıralama dropdown'ını bulun
2. İstediğiniz seçeneği seçin
3. Liste otomatik olarak sıralanır

### Sayfalama

Çok sayıda ürün olduğunda sayfalama kullanılır:

- **Sayfa Başına Ürün**: 16 ürün
- **Sayfa Numaraları**: Alt kısımda görünür
- **İleri/Geri**: Ok tuşları ile gezinin

### Ürün Detayı

Bir ürün kartına tıkladığınızda:

1. **Ürün Bilgileri**:
   - Marka ve Model
   - Fiyat (Eski ve Yeni)
   - Satıcı
   - Stok Durumu

2. **Ek Özellikler**:
   - Renk
   - Hafıza
   - Kampanya Bilgileri

3. **Eylem Butonları**:
   - "Ürünü Görüntüle": Orijinal siteye gider
   - "Favorilere Ekle": (Gelecek özellik)

### Arama

1. Üst kısımdaki arama kutusuna yazın
2. Örnek: "iPhone 16 128 GB"
3. Enter'a basın
4. Sonuçlar filtrelenir

## 📊 Fiyat Tahmini

### Tahmin Yapma

```bash
cd PricePrediction
python main.py
```

### Script Parametrelerini Değiştirme

`main.py` dosyasını düzenleyin:

```python
# Analiz edilecek ürün
urun_adi = "iPhone 16 128 GB"  # İstediğiniz ürünü girin

# Tahmin adım sayısı (tahmin_yap.py içinde)
adim_sayisi = 30  # 30 günlük tahmin
```

### ARIMA Model Parametreleri

`model_egit.py` dosyasında:

```python
def arima_modeli_egit(fiyat_verisi, p=3, d=1, q=2):
    # p: AutoRegressive order
    # d: Integrated order (differencing)
    # q: Moving Average order
```

**Parametre Açıklamaları**:
- **p (AR)**: Önceki değerlerin etkisi
- **d (I)**: Trend istasyonluğu
- **q (MA)**: Önceki hataların etkisi

### Grafik Görselleştirme

Tahmin tamamlandığında otomatik olarak grafik açılır:

- **Mavi Çizgi**: Geçmiş fiyatlar
- **Kırmızı Kesikli Çizgi**: Tahmin edilen fiyatlar
- **X Ekseni**: Tarih
- **Y Ekseni**: Fiyat (TL)

### Grafik Kaydetme

Grafiği kaydetmek için `grafik_ciz.py` dosyasını düzenleyin:

```python
def grafik_ciz(gercek_tarihler, gercek_fiyatlar, tahmin_tarihler, tahmin_fiyatlar):
    # ... mevcut kod ...
    
    # Grafik kaydet
    plt.savefig('fiyat_tahmini.png', dpi=300, bbox_inches='tight')
    plt.show()
```

## 💡 İpuçları ve Püf Noktaları

### Web Scraping İpuçları

#### 1. Hata Yönetimi
```python
try:
    # Scraping kodu
except Exception as e:
    print(f"Hata: {e}")
    # Log dosyasına kaydet
```

#### 2. Bekleme Süreleri
- Çok hızlı scraping yapmayın (ban riski)
- Sayfa yüklenmesi için yeterli süre bekleyin
- Rastgele bekleme süreleri kullanın

#### 3. Headless Mode
```python
chrome_options.add_argument("--headless")
```
Arka planda çalışır, görsel olmaz.

#### 4. User-Agent Ayarlama
```python
chrome_options.add_argument("user-agent=Mozilla/5.0...")
```
Bot olarak algılanmayı önler.

### Web Uygulaması İpuçları

#### 1. Performans
- Sayfalama kullanın (çok fazla ürün varsa)
- Cache mekanizması ekleyin
- Lazy loading kullanın

#### 2. Güvenlik
- SQL Injection koruması (parametreli sorgular)
- XSS koruması
- HTTPS kullanın

#### 3. Responsive Tasarım
- Mobil cihazlarda test edin
- Bootstrap grid sistemini kullanın

### Fiyat Tahmini İpuçları

#### 1. Veri Kalitesi
- Yeterli veri noktası olmalı (en az 30)
- Eksik verileri temizleyin
- Aykırı değerleri kontrol edin

#### 2. Model Seçimi
- Farklı parametreler deneyin
- AIC/BIC kriterlerine bakın
- Cross-validation yapın

#### 3. Tahmin Doğruluğu
- Geçmiş verilerle test edin
- MAPE (Mean Absolute Percentage Error) hesaplayın
- Model performansını izleyin

## 🔄 Günlük İş Akışı

### Sabah Rutini (06:00-09:00)

1. **06:00** - Scraping başlat
   ```bash
   cd WebScraping/HepsiBurada
   python hepsiBurada.py
   ```

2. **07:00** - Veri işleme
   - Duplikasyon kontrolü
   - Fiyat güncellemeleri
   - Veritabanı yedekleme

3. **08:00** - Model eğitimi
   ```bash
   cd PricePrediction
   python main.py
   ```

4. **09:00** - Raporlama
   - Grafikleri kaydet
   - Web arayüzünü kontrol et

### Haftalık Bakım

- **Pazartesi**: Veritabanı yedekleme
- **Çarşamba**: Model performans analizi
- **Cuma**: Kod güncellemeleri

## 📈 Performans İzleme

### Log Dosyaları

```bash
# Scraping logları
WebScraping/logs/scraping.log

# Web uygulaması logları
WebApplication/logs/webapp.log

# Tahmin logları
PricePrediction/logs/prediction.log
```

### Veritabanı İstatistikleri

```sql
-- Toplam ürün sayısı
SELECT COUNT(*) FROM Urun;

-- Günlük güncelleme sayısı
SELECT COUNT(*) FROM Urun_Eski_Fiyat 
WHERE Tarih >= DATEADD(day, -1, GETDATE());

-- En çok güncellenen ürünler
SELECT TOP 10 u.Model, COUNT(*) as Guncelleme_Sayisi
FROM Urun u
JOIN Urun_Eski_Fiyat uef ON u.Urun_Id = uef.Urun_Id
GROUP BY u.Model
ORDER BY Guncelleme_Sayisi DESC;
```

## 🎯 En İyi Pratikler

### 1. Veri Toplama
- Günlük olarak düzenli scraping yapın
- Farklı saatlerde scraping yapın
- Hata durumlarında yeniden deneme mekanizması kullanın

### 2. Veri Saklama
- Düzenli yedekleme yapın
- Eski verileri arşivleyin
- Veritabanı performansını izleyin

### 3. Model Eğitimi
- Haftalık olarak modeli yeniden eğitin
- Farklı parametreleri deneyin
- Tahmin doğruluğunu izleyin

### 4. Web Uygulaması
- Kullanıcı geri bildirimlerini toplayın
- Performans metriklerini izleyin
- Güvenlik güncellemelerini yapın

## 🆘 Yardım ve Destek

Sorun yaşıyorsanız:

1. [Issues](https://github.com/kullaniciadi/PriceComparisonSystem/issues) sayfasına bakın
2. [Documentation](https://github.com/kullaniciadi/PriceComparisonSystem/tree/main/Documentation) klasörünü inceleyin
3. Yeni bir Issue açın
4. Detaylı bilgi verin (hata mesajları, adımlar, ekran görüntüleri)

---

**İyi Kullanımlar! 🚀**

