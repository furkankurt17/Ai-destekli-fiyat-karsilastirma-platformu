# API Dokümantasyonu

Bu dokümantasyon, gelecekte eklenmesi planlanan REST API için hazırlanmıştır.

## 📋 İçindekiler

- [Genel Bakış](#genel-bakış)
- [Kimlik Doğrulama](#kimlik-doğrulama)
- [Endpoint'ler](#endpointler)
- [Hata Kodları](#hata-kodları)
- [Örnekler](#örnekler)

## 🌐 Genel Bakış

### Base URL
```
https://api.pricecomparison.com/v1
```

### Format
Tüm istekler ve yanıtlar JSON formatındadır.

### Rate Limiting
- **Ücretsiz**: 100 istek/saat
- **Premium**: 1000 istek/saat
- **Enterprise**: Sınırsız

## 🔐 Kimlik Doğrulama

### API Key Kullanımı

Her istekte API key gönderilmelidir:

```http
GET /api/v1/products HTTP/1.1
Host: api.pricecomparison.com
Authorization: Bearer YOUR_API_KEY
```

### API Key Alma

1. [API Keys](https://api.pricecomparison.com/keys) sayfasına gidin
2. Yeni bir API key oluşturun
3. Key'i güvenli bir yerde saklayın

## 📡 Endpoint'ler

### Ürünler

#### Tüm Ürünleri Listele

```http
GET /api/v1/products
```

**Query Parametreleri:**
| Parametre | Tip | Açıklama | Varsayılan |
|-----------|-----|----------|------------|
| category | string | Kategori (iphone, android, laptop, tablet) | - |
| brand | string | Marka | - |
| min_price | number | Minimum fiyat | - |
| max_price | number | Maksimum fiyat | - |
| page | number | Sayfa numarası | 1 |
| limit | number | Sayfa başına ürün | 20 |
| sort | string | Sıralama (price_asc, price_desc, date_desc) | date_desc |

**Örnek İstek:**
```bash
curl -X GET "https://api.pricecomparison.com/v1/products?category=iphone&brand=Apple&page=1&limit=20" \
  -H "Authorization: Bearer YOUR_API_KEY"
```

**Örnek Yanıt:**
```json
{
  "success": true,
  "data": {
    "products": [
      {
        "id": 1,
        "brand": "Apple",
        "model": "iPhone 16",
        "price": 45000,
        "old_price": 47000,
        "discount": 2000,
        "discount_percentage": 4.26,
        "seller": "HepsiBurada",
        "stock": "in_stock",
        "image_url": "https://example.com/image.jpg",
        "product_url": "https://hepsiburada.com/iphone-16",
        "features": {
          "color": "Mavi",
          "storage": "128 GB"
        },
        "updated_at": "2024-01-15T10:30:00Z"
      }
    ],
    "pagination": {
      "current_page": 1,
      "total_pages": 10,
      "total_items": 200,
      "items_per_page": 20
    }
  }
}
```

#### Ürün Detayı

```http
GET /api/v1/products/{id}
```

**Örnek İstek:**
```bash
curl -X GET "https://api.pricecomparison.com/v1/products/123" \
  -H "Authorization: Bearer YOUR_API_KEY"
```

**Örnek Yanıt:**
```json
{
  "success": true,
  "data": {
    "id": 123,
    "brand": "Apple",
    "model": "iPhone 16",
    "price": 45000,
    "old_price": 47000,
    "discount": 2000,
    "discount_percentage": 4.26,
    "sellers": [
      {
        "name": "HepsiBurada",
        "price": 45000,
        "stock": "in_stock",
        "url": "https://hepsiburada.com/iphone-16"
      },
      {
        "name": "Trendyol",
        "price": 45500,
        "stock": "in_stock",
        "url": "https://trendyol.com/iphone-16"
      }
    ],
    "features": {
      "color": "Mavi",
      "storage": "128 GB",
      "screen_size": "6.1 inch",
      "camera": "48 MP"
    },
    "price_history": [
      {
        "date": "2024-01-01",
        "price": 47000
      },
      {
        "date": "2024-01-08",
        "price": 46500
      },
      {
        "date": "2024-01-15",
        "price": 45000
      }
    ],
    "updated_at": "2024-01-15T10:30:00Z"
  }
}
```

### Fiyat Tahmini

#### Ürün Fiyat Tahmini

```http
GET /api/v1/products/{id}/price-prediction
```

**Query Parametreleri:**
| Parametre | Tip | Açıklama | Varsayılan |
|-----------|-----|----------|------------|
| days | number | Tahmin gün sayısı | 30 |

**Örnek İstek:**
```bash
curl -X GET "https://api.pricecomparison.com/v1/products/123/price-prediction?days=30" \
  -H "Authorization: Bearer YOUR_API_KEY"
```

**Örnek Yanıt:**
```json
{
  "success": true,
  "data": {
    "product_id": 123,
    "product_name": "iPhone 16 128 GB",
    "current_price": 45000,
    "prediction": {
      "model": "ARIMA(3,1,2)",
      "accuracy": 0.82,
      "forecast": [
        {
          "date": "2024-01-16",
          "predicted_price": 44800,
          "confidence_interval": {
            "lower": 43500,
            "upper": 46100
          }
        },
        {
          "date": "2024-01-17",
          "predicted_price": 44600,
          "confidence_interval": {
            "lower": 43300,
            "upper": 45900
          }
        }
      ]
    },
    "generated_at": "2024-01-15T10:30:00Z"
  }
}
```

### Karşılaştırma

#### Ürün Karşılaştırma

```http
POST /api/v1/compare
```

**İstek Gövdesi:**
```json
{
  "product_ids": [123, 456, 789]
}
```

**Örnek İstek:**
```bash
curl -X POST "https://api.pricecomparison.com/v1/compare" \
  -H "Authorization: Bearer YOUR_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{"product_ids": [123, 456, 789]}'
```

**Örnek Yanıt:**
```json
{
  "success": true,
  "data": {
    "products": [
      {
        "id": 123,
        "name": "iPhone 16 128 GB",
        "price": 45000,
        "best_price": true
      },
      {
        "id": 456,
        "name": "iPhone 16 128 GB",
        "price": 45500,
        "best_price": false
      },
      {
        "id": 789,
        "name": "iPhone 16 128 GB",
        "price": 46000,
        "best_price": false
      }
    ],
    "price_difference": {
      "min": 45000,
      "max": 46000,
      "difference": 1000
    }
  }
}
```

### Kategoriler

#### Kategorileri Listele

```http
GET /api/v1/categories
```

**Örnek Yanıt:**
```json
{
  "success": true,
  "data": {
    "categories": [
      {
        "id": 1,
        "name": "iPhone",
        "slug": "iphone",
        "product_count": 250
      },
      {
        "id": 2,
        "name": "Android",
        "slug": "android",
        "product_count": 500
      },
      {
        "id": 3,
        "name": "Laptop",
        "slug": "laptop",
        "product_count": 300
      },
      {
        "id": 4,
        "name": "Tablet",
        "slug": "tablet",
        "product_count": 150
      }
    ]
  }
}
```

### Markalar

#### Markaları Listele

```http
GET /api/v1/brands
```

**Query Parametreleri:**
| Parametre | Tip | Açıklama |
|-----------|-----|----------|
| category | string | Kategori filtresi |

**Örnek Yanıt:**
```json
{
  "success": true,
  "data": {
    "brands": [
      {
        "id": 1,
        "name": "Apple",
        "product_count": 150
      },
      {
        "id": 2,
        "name": "Samsung",
        "product_count": 200
      }
    ]
  }
}
```

## ⚠️ Hata Kodları

### HTTP Status Kodları

| Kod | Açıklama |
|-----|----------|
| 200 | Başarılı |
| 201 | Oluşturuldu |
| 400 | Geçersiz İstek |
| 401 | Yetkisiz |
| 403 | Yasaklı |
| 404 | Bulunamadı |
| 429 | Çok Fazla İstek |
| 500 | Sunucu Hatası |

### Hata Yanıt Formatı

```json
{
  "success": false,
  "error": {
    "code": "INVALID_REQUEST",
    "message": "Geçersiz parametre",
    "details": {
      "field": "category",
      "reason": "Kategori bulunamadı"
    }
  }
}
```

### Hata Kodları

| Kod | Açıklama |
|-----|----------|
| INVALID_REQUEST | Geçersiz istek |
| UNAUTHORIZED | Yetkisiz erişim |
| FORBIDDEN | Erişim yasak |
| NOT_FOUND | Kaynak bulunamadı |
| RATE_LIMIT_EXCEEDED | Rate limit aşıldı |
| INTERNAL_ERROR | Sunucu hatası |

## 💡 Örnekler

### Python

```python
import requests

API_KEY = "YOUR_API_KEY"
BASE_URL = "https://api.pricecomparison.com/v1"

headers = {
    "Authorization": f"Bearer {API_KEY}",
    "Content-Type": "application/json"
}

# Ürünleri listele
response = requests.get(
    f"{BASE_URL}/products",
    headers=headers,
    params={
        "category": "iphone",
        "brand": "Apple",
        "page": 1,
        "limit": 20
    }
)

products = response.json()
print(products)

# Ürün detayı
product_id = 123
response = requests.get(
    f"{BASE_URL}/products/{product_id}",
    headers=headers
)

product = response.json()
print(product)

# Fiyat tahmini
response = requests.get(
    f"{BASE_URL}/products/{product_id}/price-prediction",
    headers=headers,
    params={"days": 30}
)

prediction = response.json()
print(prediction)
```

### JavaScript

```javascript
const API_KEY = "YOUR_API_KEY";
const BASE_URL = "https://api.pricecomparison.com/v1";

const headers = {
    "Authorization": `Bearer ${API_KEY}`,
    "Content-Type": "application/json"
};

// Ürünleri listele
async function getProducts() {
    const response = await fetch(
        `${BASE_URL}/products?category=iphone&brand=Apple&page=1&limit=20`,
        { headers }
    );
    
    const data = await response.json();
    console.log(data);
}

// Ürün detayı
async function getProductDetail(productId) {
    const response = await fetch(
        `${BASE_URL}/products/${productId}`,
        { headers }
    );
    
    const data = await response.json();
    console.log(data);
}

// Fiyat tahmini
async function getPricePrediction(productId, days = 30) {
    const response = await fetch(
        `${BASE_URL}/products/${productId}/price-prediction?days=${days}`,
        { headers }
    );
    
    const data = await response.json();
    console.log(data);
}
```

### cURL

```bash
# Ürünleri listele
curl -X GET "https://api.pricecomparison.com/v1/products?category=iphone" \
  -H "Authorization: Bearer YOUR_API_KEY"

# Ürün detayı
curl -X GET "https://api.pricecomparison.com/v1/products/123" \
  -H "Authorization: Bearer YOUR_API_KEY"

# Fiyat tahmini
curl -X GET "https://api.pricecomparison.com/v1/products/123/price-prediction?days=30" \
  -H "Authorization: Bearer YOUR_API_KEY"
```

## 📊 Webhook'lar

### Ürün Fiyat Değişikliği

```http
POST https://your-domain.com/webhook/price-change
```

**Payload:**
```json
{
  "event": "price_change",
  "product_id": 123,
  "old_price": 47000,
  "new_price": 45000,
  "change_percentage": -4.26,
  "timestamp": "2024-01-15T10:30:00Z"
}
```

## 🔄 WebSocket

### Gerçek Zamanlı Fiyat Güncellemeleri

```javascript
const ws = new WebSocket('wss://api.pricecomparison.com/v1/ws');

ws.onopen = () => {
    // Belirli ürünleri dinle
    ws.send(JSON.stringify({
        action: 'subscribe',
        product_ids: [123, 456, 789]
    }));
};

ws.onmessage = (event) => {
    const data = JSON.parse(event.data);
    console.log('Fiyat güncellendi:', data);
};
```

## 📝 Notlar

- Tüm tarihler ISO 8601 formatındadır (UTC)
- Fiyatlar Türk Lirası (TRY) cinsindendir
- Rate limit aşıldığında 429 hatası döner
- API key her istekte gönderilmelidir

## 🆘 Destek

Sorularınız için:
- Email: api-support@pricecomparison.com
- Dokümantasyon: https://docs.pricecomparison.com
- GitHub: https://github.com/pricecomparison/api

---

**Not**: Bu API henüz geliştirilme aşamasındadır ve gelecekte kullanıma sunulacaktır.

