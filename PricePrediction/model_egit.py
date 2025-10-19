from statsmodels.tsa.arima.model import ARIMA

def arima_modeli_egit(fiyat_verisi, p=3, d=1, q=2):
    model = ARIMA(fiyat_verisi, order=(p, d, q))
    model_fit = model.fit()
    return model_fit
