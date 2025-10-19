# Katkıda Bulunma Rehberi

Bu projeye katkıda bulunmak istediğiniz için teşekkürler! 🎉

## 🚀 Başlangıç

1. Projeyi fork edin
2. Repository'nizi klonlayın
3. Yeni bir branch oluşturun (`git checkout -b feature/amazing-feature`)
4. Değişikliklerinizi commit edin (`git commit -m 'Add amazing feature'`)
5. Branch'inizi push edin (`git push origin feature/amazing-feature`)
6. Pull Request açın

## 📝 Kod Standartları

### Python
- PEP 8 stil rehberine uyun
- Fonksiyon ve değişken isimleri açıklayıcı olsun
- Her fonksiyon için docstring ekleyin
- Maksimum satır uzunluğu: 100 karakter

```python
def urun_fiyatini_al(urun_id: int) -> float:
    """
    Verilen ürün ID'sine göre fiyat bilgisini döndürür.
    
    Args:
        urun_id: Ürün ID'si
        
    Returns:
        Ürün fiyatı
    """
    # Kod buraya
    pass
```

### C# (ASP.NET Core)
- C# kodlama standartlarına uyun
- PascalCase kullanın (sınıflar, metodlar)
- camelCase kullanın (değişkenler, parametreler)
- XML dokümantasyon ekleyin

```csharp
/// <summary>
/// Ürün bilgilerini getirir
/// </summary>
/// <param name="id">Ürün ID'si</param>
/// <returns>Ürün nesnesi</returns>
public Urun GetUrun(int id)
{
    // Kod buraya
}
```

## 🧪 Test Etme

### Python Testleri
```bash
cd WebScraping
python -m pytest tests/
```

### .NET Testleri
```bash
cd WebApplication
dotnet test
```

## 📚 Dokümantasyon

- Yeni özellikler için README'yi güncelleyin
- Kod değişikliklerini açıklayan commit mesajları yazın
- Pull Request açarken değişiklikleri detaylı açıklayın

## 🐛 Bug Raporlama

Bug bulduysanız:

1. Issue açın
2. Sorunu açık bir şekilde tanımlayın
3. Adımları tekrarlayın
4. Beklenen ve gerçek davranışı açıklayın
5. Ekran görüntüsü ekleyin (varsa)
6. Ortam bilgilerini paylaşın (OS, Python/.NET versiyonu)

## 💡 Özellik İstekleri

Yeni özellik önerisi için:

1. Issue açın
2. Özelliği detaylı açıklayın
3. Neden yararlı olacağını belirtin
4. Olası implementasyon önerileri sunun

## 🔍 Code Review Süreci

1. Pull Request açıldığında otomatik kontroller çalışır
2. En az bir maintainer review yapar
3. Değişiklikler onaylandıktan sonra merge edilir

## 📖 Kaynaklar

- [Python PEP 8](https://pep8.org/)
- [C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/inside-a-program/coding-conventions)
- [Git Commit Message Best Practices](https://chris.beams.io/posts/git-commit/)

## ❓ Sorular?

Herhangi bir sorunuz varsa Issue açmaktan çekinmeyin!

