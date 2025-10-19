let currentPage = 1; // İlk sayfa
let isLoading = false; // Yükleme durumu

// Sayfa sonuna ulaşma kontrolü
window.addEventListener("scroll", () => {
    if ((window.innerHeight + window.scrollY) >= document.body.offsetHeight && !isLoading) {
        isLoading = true;
        loadMoreProducts();
    }
});

// Ürünleri AJAX ile yükle
function loadMoreProducts() {
    const loadingDiv = document.getElementById("loading");
    loadingDiv.style.display = "block"; // Yükleniyor göstergesi

    fetch(`/Home/GetProducts?page=${++currentPage}`)
        .then(response => response.json())
        .then(data => {
            if (data.length === 0) {
                // Daha fazla ürün yoksa
                loadingDiv.innerHTML = "<p>Tüm ürünler yüklendi!</p>";
                return;
            }

            const urunListesi = document.getElementById("urunListesi");
            data.forEach(urun => {
                const urunItem = document.createElement("div");
                urunItem.className = "urun-item";
                urunItem.innerHTML = `
                    <div class="urun-gorsel">
                        <img src="${urun.urungorsel}" alt="Ürün Görseli">
                    </div>
                    <div class="urun-detay">
                        <h4>${urun.marka} - ${urun.model}</h4>
                        <p><strong>Fiyat:</strong> ${urun.yeniFiyat} TL</p>
                        <p><strong>Renk:</strong> ${urun.renk}</p>
                        <p><strong>Hafıza:</strong> ${urun.hafiza}</p>
                        <p><strong>Satıcı:</strong> ${urun.satici}</p>
                    </div>
                    <a href="${urun.urunurl}" class="linke-git" target="_blank">Ürüne Git</a>
                    <p class="guncelleme-tarihi">Son Güncelleme: ${urun.guncellemeTarihi}</p>
                `;
                urunListesi.appendChild(urunItem);
            });

            isLoading = false;
            loadingDiv.style.display = "none"; // Yükleniyor göstergesini kaldır
        })
        .catch(error => {
            console.error("Ürün yüklenirken bir hata oluştu:", error);
            isLoading = false;
            loadingDiv.style.display = "none"; // Yükleniyor göstergesini kaldır
        });
}
// Favorilere Ekleme ve Çıkarma
function toggleFavorite(productId, element) {
    let favorites = JSON.parse(localStorage.getItem("favorites")) || [];

    if (favorites.includes(productId)) {
        // Favoriden çıkar
        favorites = favorites.filter(id => id !== productId);
        element.classList.remove("active");
    } else {
        // Favoriye ekle
        favorites.push(productId);
        element.classList.add("active");
    }

    // Favorileri güncelle
    localStorage.setItem("favorites", JSON.stringify(favorites));
}

// Sayfa Yüklendiğinde Favori İkonlarını Güncelle
document.addEventListener("DOMContentLoaded", function () {
    let favorites = JSON.parse(localStorage.getItem("favorites")) || [];
    favorites.forEach(id => {
        const item = document.querySelector(`.urun-item[data-id="${id}"] .favorite-icon i`);
        if (item) {
            item.classList.add("active");
        }
    });
});
// Navbar'ın küçülmesi için scroll olayını dinleyelim
// Sayfa kaydırma olayını dinleyelim
// Navbar'ın küçülmesi için scroll olayını dinleyelim
document.addEventListener("scroll", function () {
    const navbar = document.querySelector(".navbar");

    // Sayfa kaydırma mesafesi kontrolü
    if (window.scrollY > 50) {
        navbar.classList.add("scrolled"); // Scrolled sınıfı eklenir
    } else {
        navbar.classList.remove("scrolled"); // Scrolled sınıfı kaldırılır
    }
});
window.addEventListener('scroll', function () {
    var form = document.querySelector('.filter-form');
    if (window.scrollY > 100) {  // Sayfa 100px kaydırıldığında
        form.classList.add('scrolled');
    } else {
        form.classList.remove('scrolled');
    }
});

window.addEventListener("scroll", () => {
    const navbar = document.querySelector(".navbar");
    const scrollY = window.scrollY;

    // Scroll değeri 100 pikseli geçtiğinde sticky sınıfı ekle
    if (scrollY > 100) {
        navbar.classList.add("sticky");
    } else {
        navbar.classList.remove("sticky");
    }
});
