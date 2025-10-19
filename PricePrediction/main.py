from veri_isleme import veriyi_yukle, urun_fiyatlarini_getir
from model_egit import arima_modeli_egit
from tahmin_yap import fiyat_tahmini_yap
from grafik_ciz import grafik_ciz

# 📌 Veriyi yükle
fiyat_gecmisi_df, urunler_df = veriyi_yukle()

# 📌 Analiz edilecek ürünü seç
urun_adi = "iPhone 16 128 GB"

# 📌 Ürünün fiyat geçmişini al
urun_fiyat_verisi = urun_fiyatlarini_getir(urun_adi, fiyat_gecmisi_df, urunler_df)

if urun_fiyat_verisi is not None:
    # 📌 Modeli eğit
    model_fit = arima_modeli_egit(urun_fiyat_verisi["Fiyat"])

    # 📌 Gelecek fiyat tahminlerini yap
    tahmin_tarihler, tahmin_fiyatlar = fiyat_tahmini_yap(model_fit)

    # 📌 Grafik oluştur
    grafik_ciz(urun_fiyat_verisi.index, urun_fiyat_verisi["Fiyat"], tahmin_tarihler, tahmin_fiyatlar)
else:
    print(f"{urun_adi} için fiyat verisi bulunamadı.")
