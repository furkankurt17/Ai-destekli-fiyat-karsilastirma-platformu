import pandas as pd

def veriyi_yukle():
    fiyat_gecmisi_df = pd.read_csv("FiyatGecmisi.csv")
    urunler_df = pd.read_csv("Urunler.csv")
    
    fiyat_gecmisi_df["Tarih"] = pd.to_datetime(fiyat_gecmisi_df["Tarih"])
    
    return fiyat_gecmisi_df, urunler_df

def urun_fiyatlarini_getir(urun_adi, fiyat_gecmisi_df, urunler_df):
    if urun_adi in urunler_df["Model"].values:
        urun_id = urunler_df[urunler_df["Model"] == urun_adi]["ID"].values[0]
        urun_df = fiyat_gecmisi_df[fiyat_gecmisi_df["UrunID"] == urun_id]
        return urun_df.sort_values("Tarih").set_index("Tarih")
    return None
