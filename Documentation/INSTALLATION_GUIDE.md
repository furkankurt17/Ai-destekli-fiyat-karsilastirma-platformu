# Kurulum Rehberi

Bu rehber, PriceComparisonSystem projesini sıfırdan kurmak için gerekli tüm adımları içerir.

## 📋 İçindekiler

- [Sistem Gereksinimleri](#-sistem-gereksinimleri)
- [Adım Adım Kurulum](#-adım-adım-kurulum)
- [Yapılandırma](#-yapılandırma)
- [Sorun Giderme](#-sorun-giderme)

## 💻 Sistem Gereksinimleri

### Minimum Gereksinimler

#### Donanım
- **İşlemci**: Intel Core i3 veya AMD eşdeğeri
- **RAM**: 4 GB
- **Disk Alanı**: 10 GB boş alan
- **İnternet**: Sabit internet bağlantısı

#### Yazılım
- **İşletim Sistemi**: Windows 10/11, macOS, Linux
- **Python**: 3.8 veya üzeri
- **.NET SDK**: 6.0 veya üzeri
- **SQL Server**: 2019 veya üzeri
- **Chrome**: En son sürüm
- **Git**: En son sürüm

## 🚀 Adım Adım Kurulum

### 1. Repository'yi Klonlama

```bash
# GitHub'dan projeyi klonlayın
git clone https://github.com/kullaniciadi/PriceComparisonSystem.git

# Proje dizinine gidin
cd PriceComparisonSystem
```

### 2. Python Kurulumu

#### Windows
1. [Python.org](https://www.python.org/downloads/) adresinden Python 3.8+ indirin
2. İndirilen dosyayı çalıştırın
3. "Add Python to PATH" seçeneğini işaretleyin
4. "Install Now" butonuna tıklayın

#### macOS
```bash
# Homebrew ile
brew install python@3.9

# veya Python.org'dan indirin
```

#### Linux
```bash
# Ubuntu/Debian
sudo apt update
sudo apt install python3 python3-pip

# Fedora
sudo dnf install python3 python3-pip
```

#### Doğrulama
```bash
python --version
# Python 3.8.0 veya üzeri olmalı

pip --version
# pip 20.0 veya üzeri olmalı
```

### 3. Python Bağımlılıklarını Yükleme

```bash
# Proje kök dizininde
pip install -r requirements.txt
```

#### Manuel Kurulum
```bash
pip install selenium==4.15.0
pip install pandas==2.1.0
pip install numpy==1.24.3
pip install matplotlib==3.7.2
pip install statsmodels==0.14.0
pip install scipy==1.11.3
pip install pyodbc==5.1.0
```

### 4. ChromeDriver Kurulumu

#### Otomatik (Önerilen)
```bash
pip install webdriver-manager
```

#### Manuel
1. Chrome sürümünüzü kontrol edin: `chrome://version/`
2. [ChromeDriver](https://chromedriver.chromium.org/downloads) adresinden uyumlu sürümü indirin
3. İndirilen dosyayı `WebScraping/` klasörlerine kopyalayın

### 5. .NET SDK Kurulumu

#### Windows
1. [.NET Downloads](https://dotnet.microsoft.com/download) adresinden .NET 6.0 SDK'yı indirin
2. İndirilen dosyayı çalıştırın ve kurulumu tamamlayın

#### macOS
```bash
brew install --cask dotnet-sdk
```

#### Linux
```bash
# Ubuntu/Debian
wget https://dot.net/v1/dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --version 6.0.0
```

#### Doğrulama
```bash
dotnet --version
# 6.0.0 veya üzeri olmalı
```

### 6. SQL Server Kurulumu

#### Windows
1. [SQL Server Downloads](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) adresinden SQL Server 2019'u indirin
2. İndirilen dosyayı çalıştırın
3. "Basic" kurulumu seçin
4. Kurulum tamamlandığında SQL Server Management Studio (SSMS) kurun

#### macOS/Linux
Docker kullanarak SQL Server çalıştırın:
```bash
docker pull mcr.microsoft.com/mssql/server:2019-latest
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Passw0rd" \
   -p 1433:1433 --name sqlserver \
   -d mcr.microsoft.com/mssql/server:2019-latest
```

### 7. Veritabanı Kurulumu

#### SQL Server Management Studio (SSMS) ile

1. SSMS'yi açın
2. Server'a bağlanın (genellikle `localhost` veya `.\SQLEXPRESS`)
3. Authentication: Windows Authentication veya SQL Server Authentication
4. `Database/create_database.sql` dosyasını açın
5. Execute butonuna tıklayın

#### Komut Satırı ile
```bash
# Windows
sqlcmd -S localhost -i Database/create_database.sql

# Linux/macOS (Docker)
docker exec -i sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost \
   -U SA -P "YourStrong@Passw0rd" -i /path/to/create_database.sql
```

### 8. Visual Studio / Visual Studio Code Kurulumu

#### Visual Studio 2022 (Önerilen)
1. [Visual Studio Downloads](https://visualstudio.microsoft.com/downloads/) adresinden Community sürümünü indirin
2. Kurulum sırasında "ASP.NET and web development" iş yükünü seçin

#### Visual Studio Code
1. [VSCode](https://code.visualstudio.com/) adresinden indirin
2. Kurulumu tamamlayın
3. Gerekli extension'ları yükleyin:
   - C# Dev Kit
   - Python
   - SQL Server (mssql)

### 9. Proje Yapılandırması

#### Web Uygulaması Yapılandırması

`WebApplication/appsettings.json` dosyasını düzenleyin:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER\\SQLEXPRESS;Database=trendyol;Trusted_Connection=True;"
  }
}
```

**Önemli**: `YOUR_SERVER` kısmını kendi SQL Server instance adınızla değiştirin.

#### Scraping Scripts Yapılandırması

Her scraping scriptinde veritabanı bağlantısını güncelleyin:

```python
# HepsiBurada/hepsiBurada.py
conn = pyodbc.connect(
    "Driver={SQL Server};"
    "Server=YOUR_SERVER\\SQLEXPRESS;"
    "Database=Proje;"
    "Trusted_Connection=yes;"
)
```

### 10. Uygulamayı Çalıştırma

#### Web Uygulaması
```bash
cd WebApplication
dotnet restore
dotnet build
dotnet run
```

Tarayıcıda açın: `https://localhost:5001`

#### Web Scraping
```bash
cd WebScraping/HepsiBurada
python hepsiBurada.py
```

#### Fiyat Tahmini
```bash
cd PricePrediction
python main.py
```

## ⚙️ Yapılandırma

### Geliştirme Ortamı

`WebApplication/appsettings.Development.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information"
    }
  }
}
```

### Üretim Ortamı

`WebApplication/appsettings.Production.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Error"
    }
  }
}
```

### Scraping Ayarları

Her scraping scriptinde şu ayarları yapabilirsiniz:

```python
# Kaç ürün çekilecek
max_urun_sayisi = 200

# Tarayıcı ayarları
chrome_options = Options()
chrome_options.add_argument("--headless")  # Arka planda çalıştır
chrome_options.add_argument("--no-sandbox")
chrome_options.add_argument("--disable-dev-shm-usage")

# Bekleme süreleri
time.sleep(2)  # Sayfa yükleme için bekleme
```

## 🔧 Sorun Giderme

### Python Sorunları

#### "pip is not recognized"
```bash
# Python'u PATH'e ekleyin veya yeniden kurun
python -m ensurepip --upgrade
```

#### "ModuleNotFoundError"
```bash
pip install --upgrade pip
pip install -r requirements.txt
```

### .NET Sorunları

#### "dotnet command not found"
- .NET SDK'yı yeniden kurun
- PATH değişkenini kontrol edin

#### "NuGet restore failed"
```bash
dotnet nuget locals all --clear
dotnet restore
```

### SQL Server Sorunları

#### "Cannot connect to SQL Server"
1. SQL Server servisinin çalıştığını kontrol edin
2. TCP/IP protokolünün etkin olduğunu kontrol edin
3. Firewall ayarlarını kontrol edin
4. SQL Server Authentication'ı etkinleştirin

#### "Login failed for user"
1. SQL Server Management Studio'dan bağlanmayı deneyin
2. Kullanıcı adı ve şifrenizi kontrol edin
3. SQL Server Authentication modunu kontrol edin

### ChromeDriver Sorunları

#### "ChromeDriver version mismatch"
- Chrome'u güncelleyin veya ChromeDriver'ı Chrome sürümünüze uygun indirin

#### "ChromeDriver executable not found"
- ChromeDriver'ı PATH'e ekleyin veya script ile aynı klasöre koyun

### Scraping Sorunları

#### "Element not found"
- Sayfa yükleme süresini artırın
- XPath'leri güncelleyin (site yapısı değişmiş olabilir)
- Headless mode'u kapatın ve manuel test edin

#### "Rate limiting"
- Bekleme sürelerini artırın
- Daha az ürün çekin
- Proxy kullanın

## 📞 Yardım

Sorun yaşıyorsanız:

1. [Issues](https://github.com/kullaniciadi/PriceComparisonSystem/issues) sayfasına bakın
2. Yeni bir Issue açın
3. Detaylı hata mesajlarını paylaşın
4. İşletim sistemi ve versiyon bilgilerini ekleyin

## ✅ Kurulum Doğrulama

Kurulumun başarılı olduğunu doğrulamak için:

```bash
# Python
python --version
pip list

# .NET
dotnet --version
dotnet --list-sdks

# SQL Server
sqlcmd -S localhost -E -Q "SELECT @@VERSION"

# ChromeDriver
chromedriver --version
```

## 🎉 Başarılı Kurulum!

Artık projeyi kullanmaya hazırsınız! README.md dosyasına bakarak nasıl kullanılacağını öğrenebilirsiniz.

