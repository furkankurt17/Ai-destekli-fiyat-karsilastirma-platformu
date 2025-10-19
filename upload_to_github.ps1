# GitHub'a Yükleme Scripti
# Bu script'i çalıştırmak için PowerShell'i yönetici olarak açın

Write-Host "🚀 GitHub'a Yükleme Başlatılıyor..." -ForegroundColor Green

# Proje klasörüne git
Set-Location "C:\Users\Furka\Desktop\BitirmePROJESİ\PriceComparisonSystem"

Write-Host "📁 Proje klasörüne gidildi" -ForegroundColor Yellow

# Git'i başlat
Write-Host "🔄 Git başlatılıyor..." -ForegroundColor Yellow
git init

# Tüm dosyaları ekle
Write-Host "📦 Dosyalar ekleniyor..." -ForegroundColor Yellow
git add .

# İlk commit
Write-Host "💾 İlk commit yapılıyor..." -ForegroundColor Yellow
git commit -m "Initial commit: E-Ticaret Fiyat Karşılaştırma ve Tahmin Sistemi"

# Ana branch'i ayarla
Write-Host "🌿 Branch ayarlanıyor..." -ForegroundColor Yellow
git branch -M main

Write-Host "✅ Yerel Git repository hazır!" -ForegroundColor Green
Write-Host ""
Write-Host "📝 Şimdi GitHub'da repository oluşturun:" -ForegroundColor Cyan
Write-Host "   1. https://github.com adresine gidin" -ForegroundColor White
Write-Host "   2. New repository oluşturun" -ForegroundColor White
Write-Host "   3. Repository adını kopyalayın" -ForegroundColor White
Write-Host ""
Write-Host "🔗 Sonra bu komutu çalıştırın (KULLANICI_ADINIZ'ı değiştirin):" -ForegroundColor Cyan
Write-Host "   git remote add origin https://github.com/KULLANICI_ADINIZ/E-Commerce-Price-Comparison-System.git" -ForegroundColor White
Write-Host "   git push -u origin main" -ForegroundColor White
Write-Host ""

