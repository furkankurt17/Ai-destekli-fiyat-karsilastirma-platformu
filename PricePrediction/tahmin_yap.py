import pandas as pd

def fiyat_tahmini_yap(model_fit, adim_sayisi=30):
    forecast = model_fit.forecast(steps=adim_sayisi)
    tarih_baslangic = model_fit.data.dates[-1]
    gelecekteki_tarihler = pd.date_range(start=tarih_baslangic, periods=adim_sayisi+1, freq="D")[1:]
    return gelecekteki_tarihler, forecast
