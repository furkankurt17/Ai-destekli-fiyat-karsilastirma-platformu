import matplotlib.pyplot as plt
from scipy.ndimage import gaussian_filter1d

def grafik_ciz(gercek_tarihler, gercek_fiyatlar, tahmin_tarihler, tahmin_fiyatlar):
    tahmin_fiyatlar_duzgun = gaussian_filter1d(tahmin_fiyatlar, sigma=2)

    plt.figure(figsize=(10, 5))
    plt.plot(gercek_tarihler, gercek_fiyatlar, label="Geçmiş Fiyatlar", marker="o", linestyle="-")
    plt.plot(tahmin_tarihler, tahmin_fiyatlar_duzgun, label="Tahmin Edilen Fiyatlar", linestyle="--", color="red")
    plt.xlabel("Tarih")
    plt.ylabel("Fiyat (TL)")
    plt.title("Fiyat Tahmini Grafiği")
    plt.xticks(rotation=45)
    plt.legend()
    plt.grid(True)
    plt.show()
