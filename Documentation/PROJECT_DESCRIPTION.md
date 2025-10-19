# Proje Açıklaması

## 📖 Genel Bakış

Bu proje, Türkiye'nin önde gelen e-ticaret platformlarından (HepsiBurada, Trendyol, n11) ürün verilerini otomatik olarak toplayan, karşılaştıran ve gelecekteki fiyat değişimlerini tahmin eden kapsamlı bir sistemdir.

## 🎯 Proje Amacı

### Ana Amaçlar
1. **Tüketici Bilgilendirmesi**: Kullanıcıların en uygun fiyatlı ürünü bulmasına yardımcı olmak
2. **Fiyat Takibi**: Ürün fiyatlarının zaman içindeki değişimini izlemek
3. **Tahmin Modeli**: Makine öğrenmesi kullanarak gelecekteki fiyat değişimlerini tahmin etmek
4. **Veri Analizi**: E-ticaret pazarındaki trendleri analiz etmek

## 🏗️ Sistem Mimarisi

### 1. Veri Toplama Katmanı (Web Scraping)

**Teknoloji**: Python, Selenium WebDriver

**Özellikler**:
- Otomatik tarayıcı kontrolü
- Dinamik içerik yükleme
- Hata yönetimi ve yeniden deneme mekanizması
- Çoklu site desteği
- Veritabanı entegrasyonu

**Toplanan Veriler**:
- Ürün adı, marka, model
- Fiyat bilgileri (eski ve yeni fiyat)
- Stok durumu
- Satıcı bilgisi
- Ürün görselleri
- Kampanya bilgileri
- Ek özellikler (renk, hafıza, RAM, vb.)

### 2. Veri Saklama Katmanı (Database)

**Teknoloji**: SQL Server

**Veritabanı Şeması**:
```
Siteler (Site_Id, Site_Adı)
Kategoriler (Kategori_Id, Kategori_Ad)
Urun (Urun_Id, Marka, Model, Fiyat, ...)
Urun_Eski_Fiyat (Urun_Id, Fiyat, Tarih)
Mobil_Ekstra (Urun_Id, Renk, Hafıza)
Laptop_Ekstra (Urun_Id, Ram, Depolama, ...)
```

**Özellikler**:
- İlişkisel veri modeli
- Fiyat geçmişi takibi
- Normalize edilmiş yapı
- Performans optimizasyonu

### 3. Web Uygulaması Katmanı

**Teknoloji**: ASP.NET Core MVC 6.0

**Özellikler**:
- Responsive tasarım
- Sayfalama (pagination)
- Gelişmiş filtreleme
- Sıralama seçenekleri
- Arama fonksiyonu
- Dinamik içerik yükleme

**Kategoriler**:
- iPhone
- Android Telefonlar
- Laptop
- Tablet

### 4. Fiyat Tahmini Katmanı

**Teknoloji**: Python, ARIMA Modeli

**Model Detayları**:
- **ARIMA (AutoRegressive Integrated Moving Average)**
- Parametreler: p=3, d=1, q=2
- Zaman serisi analizi
- 30 günlük tahmin

**İşlem Adımları**:
1. Veri yükleme ve temizleme
2. Model eğitimi
3. Tahmin yapma
4. Grafik oluşturma
5. Sonuçları görselleştirme

## 📊 Veri Akışı

```
E-Ticaret Siteleri
        ↓
[Web Scraping Scripts]
        ↓
    SQL Server
        ↓
[Web Application] ←→ [Kullanıcı]
        ↓
[Price Prediction Model]
        ↓
    Grafikler ve Raporlar
```

## 🔄 Çalışma Akışı

### Günlük İşlemler

1. **Veri Toplama** (Sabah 06:00)
   - HepsiBurada scraping
   - Trendyol scraping
   - n11 scraping

2. **Veri İşleme** (Sabah 07:00)
   - Veri temizleme
   - Duplikasyon kontrolü
   - Fiyat güncellemeleri

3. **Model Eğitimi** (Sabah 08:00)
   - ARIMA modeli eğitimi
   - Tahminlerin oluşturulması

4. **Raporlama** (Sabah 09:00)
   - Grafiklerin oluşturulması
   - Web arayüzünde güncelleme

### Kullanıcı İşlemleri

1. Web sitesine giriş
2. Kategori seçimi
3. Filtre uygulama
4. Ürünleri karşılaştırma
5. Fiyat tahmini görüntüleme

## 🎨 Kullanıcı Arayüzü

### Ana Sayfa
- Kategori seçimi
- Popüler ürünler
- Son güncellemeler

### Ürün Listesi
- Grid görünümü
- Filtreleme paneli
- Sıralama seçenekleri
- Sayfalama

### Ürün Detay
- Ürün bilgileri
- Fiyat karşılaştırması
- Stok durumu
- Fiyat geçmişi grafiği
- Tahmin grafiği

## 🔐 Güvenlik

- SQL Injection koruması (parametreli sorgular)
- XSS koruması
- HTTPS kullanımı
- Güvenli veritabanı bağlantıları
- Rate limiting (scraping için)

## 📈 Performans Optimizasyonları

### Web Uygulaması
- Sayfalama ile veri yükleme
- Lazy loading
- Cache mekanizması
- Async/await kullanımı

### Veritabanı
- Index optimizasyonu
- Query optimizasyonu
- Connection pooling

### Scraping
- Paralel işlem
- Headless mode
- Request throttling
- Error handling

## 🚀 Gelecek Geliştirmeler

### Kısa Vadeli
- [ ] Daha fazla e-ticaret sitesi desteği
- [ ] Email bildirimleri
- [ ] Kullanıcı hesapları
- [ ] Favori ürünler
- [ ] Fiyat izleme listesi

### Orta Vadeli
- [ ] Mobil uygulama (iOS/Android)
- [ ] API servisi
- [ ] Daha gelişmiş tahmin modelleri
- [ ] Sentiment analizi
- [ ] Chatbot entegrasyonu

### Uzun Vadeli
- [ ] AI tabanlı öneri sistemi
- [ ] Blockchain tabanlı fiyat doğrulama
- [ ] Uluslararası pazar desteği
- [ ] B2B çözümler
- [ ] Marketplace entegrasyonu

## 📊 İstatistikler

### Veri Hacmi
- Günlük toplanan ürün: ~500-1000
- Toplam ürün sayısı: 10,000+
- Günlük fiyat güncelleme: 5,000+
- Veritabanı boyutu: ~2 GB

### Performans Metrikleri
- Sayfa yükleme süresi: <2 saniye
- Scraping süresi: ~30 dakika (tüm siteler)
- Model eğitim süresi: ~5 dakika
- Tahmin doğruluğu: %75-85

## 🎓 Akademik Değer

Bu proje şu konularda öğrenme sağlar:
- Web scraping teknikleri
- Veritabanı tasarımı
- Web geliştirme (ASP.NET Core)
- Makine öğrenmesi (zaman serisi)
- Veri görselleştirme
- Proje yönetimi

## 📚 Kullanılan Kaynaklar

### Dokümantasyon
- [Selenium Documentation](https://www.selenium.dev/documentation/)
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Statsmodels Documentation](https://www.statsmodels.org/)
- [Pandas Documentation](https://pandas.pydata.org/)

### Araştırma Makaleleri
- Time Series Analysis
- Web Scraping Best Practices
- E-commerce Price Comparison Systems
- ARIMA Model Implementation

## 🤝 Katkıda Bulunanlar

Bu proje açık kaynak bir projedir ve katkılarınızı bekliyoruz!

## 📞 İletişim

Sorularınız için Issue açabilir veya email gönderebilirsiniz.

---

**Not**: Bu proje eğitim amaçlı geliştirilmiştir. Ticari kullanım için ilgili sitelerin kullanım şartlarını kontrol edin.

