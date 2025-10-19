using cimrim.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    // Ürünleri filtreleyerek listele
    public IActionResult Index(int page = 1, string searchModel = "", string searchHafiza = "", string searchRenk = "", string sortOrder = "")
    {
        int pageSize = 16; // Sayfa başına gösterilecek ürün sayısı
        int skip = (page - 1) * pageSize; // Sayfa numarasına göre kaç ürün atlanacak

        List<Urun> urunListesi = new List<Urun>();
        int totalItems = 0;

        try
        {
            using (SqlConnection conn = new SqlConnection("Server=CFK\\SQLEXPRESS;Database=trendyol;Trusted_Connection=True;"))
            {
                conn.Open();

                // TrendyolAndroid sorgusu (fiyatlı, filtrelenmiş ürün sayısını alıyoruz)
                string queryCount = "SELECT COUNT(*) FROM [dbo].[TrendyolAndroid] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryCount += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryCount += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryCount += " AND Renk LIKE @searchRenk";

                SqlCommand cmdCount = new SqlCommand(queryCount, conn);
                cmdCount.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdCount.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdCount.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");

                totalItems = (int)cmdCount.ExecuteScalar();

                // Total Pages calculation
                int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                // TrendyolAndroid sorgusu (veritabanı sonuçları)
                string queryIphone = "SELECT [Id], [Marka], [Model], [Hafıza], [Renk], [EskiFiyat], [YeniFiyat], [Urunurl], [Urungorsel], [Satici], [Guncellemetarihi], [Stok], [Dikkat], [Kampanya] FROM [dbo].[TrendyolAndroid] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryIphone += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryIphone += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryIphone += " AND Renk LIKE @searchRenk";

                // Sıralama
                if (sortOrder == "asc")
                {
                    queryIphone += " ORDER BY YeniFiyat ASC";
                }
                else if (sortOrder == "desc")
                {
                    queryIphone += " ORDER BY YeniFiyat DESC";
                }
                else
                {
                    queryIphone += " ORDER BY Guncellemetarihi DESC"; // Varsayılan sıralama
                }

                queryIphone += " OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                SqlCommand cmdIphone = new SqlCommand(queryIphone, conn);
                cmdIphone.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdIphone.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdIphone.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");
                cmdIphone.Parameters.AddWithValue("@skip", skip);
                cmdIphone.Parameters.AddWithValue("@pageSize", pageSize);

                SqlDataReader readerIphone = cmdIphone.ExecuteReader();
                while (readerIphone.Read())
                {
                    Urun urun = new Urun
                    {
                        Id = Convert.ToInt32(readerIphone["Id"]),
                        Marka = readerIphone["Marka"].ToString(),
                        Model = readerIphone["Model"].ToString(),
                        Hafiza = readerIphone["Hafıza"].ToString(),
                        Renk = readerIphone["Renk"].ToString(),
                        EskiFiyat = readerIphone["EskiFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerIphone["EskiFiyat"]) : 0f,
                        YeniFiyat = readerIphone["YeniFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerIphone["YeniFiyat"]) : 0f,
                        Urunurl = readerIphone["Urunurl"].ToString(),
                        Urungorsel = readerIphone["Urungorsel"].ToString(),
                        Satici = readerIphone["Satici"].ToString(),
                        Stok = readerIphone["Stok"] != DBNull.Value ? readerIphone["Stok"].ToString() : string.Empty,
                        GuncellemeTarihi = readerIphone["Guncellemetarihi"].ToString(),
                        Dikkat = readerIphone["Dikkat"].ToString(),
                        Kampanya = readerIphone["Kampanya"].ToString()
                    };
                    urunListesi.Add(urun);
                }
                readerIphone.Close();

                // Pass totalPages to the view
                ViewBag.TotalPages = totalPages;
                ViewBag.CurrentPage = page;
            }

            // HepsiBuradaAndroid için bağlantı ve sorgu
            using (SqlConnection connHepsi = new SqlConnection("Server=CFK\\SQLEXPRESS;Database=HepsiBurada;Trusted_Connection=True;"))
            {
                connHepsi.Open();

                // HepsiBuradaAndroid sorgusu (fiyatlı, filtrelenmiş ürün sayısını alıyoruz)
                string queryCountHepsi = "SELECT COUNT(*) FROM [dbo].[HepsiBuradaAndroid] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryCountHepsi += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryCountHepsi += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryCountHepsi += " AND Renk LIKE @searchRenk";

                SqlCommand cmdCountHepsi = new SqlCommand(queryCountHepsi, connHepsi);
                cmdCountHepsi.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdCountHepsi.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdCountHepsi.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");

                totalItems = (int)cmdCountHepsi.ExecuteScalar();

                // Total Pages calculation
                int totalPagesHepsi = (int)Math.Ceiling((double)totalItems / pageSize);

                // HepsiBuradaAndroid sorgusu (veritabanı sonuçları)
                string queryHepsiIphone = "SELECT [Id], [Marka], [Model], [Hafıza], [Renk], [EskiFiyat], [YeniFiyat], [Urunurl], [Urungorsel], [Satici], [Guncellemetarihi], [Stok], [Dikkat], [Kampanya] FROM [dbo].[HepsiBuradaAndroid] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryHepsiIphone += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryHepsiIphone += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryHepsiIphone += " AND Renk LIKE @searchRenk";

                // Sıralama
                if (sortOrder == "asc")
                {
                    queryHepsiIphone += " ORDER BY YeniFiyat ASC";
                }
                else if (sortOrder == "desc")
                {
                    queryHepsiIphone += " ORDER BY YeniFiyat DESC";
                }
                else
                {
                    queryHepsiIphone += " ORDER BY Guncellemetarihi DESC"; // Varsayılan sıralama
                }

                queryHepsiIphone += " OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                SqlCommand cmdHepsiIphone = new SqlCommand(queryHepsiIphone, connHepsi);
                cmdHepsiIphone.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@skip", skip);
                cmdHepsiIphone.Parameters.AddWithValue("@pageSize", pageSize);

                SqlDataReader readerHepsiIphone = cmdHepsiIphone.ExecuteReader();
                while (readerHepsiIphone.Read())
                {
                    Urun urun = new Urun
                    {
                        Id = Convert.ToInt32(readerHepsiIphone["Id"]),
                        Marka = readerHepsiIphone["Marka"].ToString(),
                        Model = readerHepsiIphone["Model"].ToString(),
                        Hafiza = readerHepsiIphone["Hafıza"].ToString(),
                        Renk = readerHepsiIphone["Renk"].ToString(),
                        EskiFiyat = readerHepsiIphone["EskiFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerHepsiIphone["EskiFiyat"]) : 0f,
                        YeniFiyat = readerHepsiIphone["YeniFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerHepsiIphone["YeniFiyat"]) : 0f,
                        Urunurl = readerHepsiIphone["Urunurl"].ToString(),
                        Urungorsel = readerHepsiIphone["Urungorsel"].ToString(),
                        Satici = readerHepsiIphone["Satici"].ToString(),
                        Stok = readerHepsiIphone["Stok"] != DBNull.Value ? readerHepsiIphone["Stok"].ToString() : string.Empty,
                        GuncellemeTarihi = readerHepsiIphone["Guncellemetarihi"].ToString(),
                        Dikkat = readerHepsiIphone["Dikkat"].ToString(),
                        Kampanya = readerHepsiIphone["Kampanya"].ToString()
                    };
                    urunListesi.Add(urun);
                }
                readerHepsiIphone.Close();

                // Pass totalPages to the view
                ViewBag.TotalPages = totalPagesHepsi;
                ViewBag.CurrentPage = page;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("Veritabanına bağlanırken hata oluştu: " + ex.Message);
            ViewBag.ErrorMessage = "Veritabanına bağlanırken bir hata oluştu. Lütfen tekrar deneyin.";
        }


        // Filtreleme formu için ViewData
        ViewData["SearchModel"] = searchModel;
        ViewData["SearchHafiza"] = searchHafiza;
        ViewData["SearchRenk"] = searchRenk;
        ViewData["SortOrder"] = sortOrder;

        // Ürünleri al ve filtrele
        ViewData["CurrentPage"] = page;

        return View(urunListesi);
    }


    public IActionResult Android(int page = 1, string searchModel = "", string searchHafiza = "", string searchRenk = "", string sortOrder = "")
    {
        int pageSize = 16; // Sayfa başına gösterilecek ürün sayısı
        int skip = (page - 1) * pageSize; // Sayfa numarasına göre kaç ürün atlanacak

        List<Urun> urunListesi = new List<Urun>();
        int totalItems = 0;

        try
        {
            using (SqlConnection conn = new SqlConnection("Server=CFK\\SQLEXPRESS;Database=trendyol;Trusted_Connection=True;"))
            {
                conn.Open();

                // TrendyolAndroid sorgusu (fiyatlı, filtrelenmiş ürün sayısını alıyoruz)
                string queryCount = "SELECT COUNT(*) FROM [dbo].[TrendyolAndroid] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryCount += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryCount += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryCount += " AND Renk LIKE @searchRenk";

                SqlCommand cmdCount = new SqlCommand(queryCount, conn);
                cmdCount.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdCount.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdCount.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");

                totalItems = (int)cmdCount.ExecuteScalar();

                // Total Pages calculation
                int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                // TrendyolAndroid sorgusu (veritabanı sonuçları)
                string queryIphone = "SELECT [Id], [Marka], [Model], [Hafıza], [Renk], [EskiFiyat], [YeniFiyat], [Urunurl], [Urungorsel], [Satici], [Guncellemetarihi], [Stok], [Dikkat], [Kampanya] FROM [dbo].[TrendyolAndroid] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryIphone += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryIphone += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryIphone += " AND Renk LIKE @searchRenk";

                // Sıralama
                if (sortOrder == "asc")
                {
                    queryIphone += " ORDER BY YeniFiyat ASC";
                }
                else if (sortOrder == "desc")
                {
                    queryIphone += " ORDER BY YeniFiyat DESC";
                }
                else
                {
                    queryIphone += " ORDER BY Guncellemetarihi DESC"; // Varsayılan sıralama
                }

                queryIphone += " OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                SqlCommand cmdIphone = new SqlCommand(queryIphone, conn);
                cmdIphone.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdIphone.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdIphone.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");
                cmdIphone.Parameters.AddWithValue("@skip", skip);
                cmdIphone.Parameters.AddWithValue("@pageSize", pageSize);

                SqlDataReader readerIphone = cmdIphone.ExecuteReader();
                while (readerIphone.Read())
                {
                    Urun urun = new Urun
                    {
                        Id = Convert.ToInt32(readerIphone["Id"]),
                        Marka = readerIphone["Marka"].ToString(),
                        Model = readerIphone["Model"].ToString(),
                        Hafiza = readerIphone["Hafıza"].ToString(),
                        Renk = readerIphone["Renk"].ToString(),
                        EskiFiyat = readerIphone["EskiFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerIphone["EskiFiyat"]) : 0f,
                        YeniFiyat = readerIphone["YeniFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerIphone["YeniFiyat"]) : 0f,
                        Urunurl = readerIphone["Urunurl"].ToString(),
                        Urungorsel = readerIphone["Urungorsel"].ToString(),
                        Satici = readerIphone["Satici"].ToString(),
                        Stok = readerIphone["Stok"] != DBNull.Value ? readerIphone["Stok"].ToString() : string.Empty,
                        GuncellemeTarihi = readerIphone["Guncellemetarihi"].ToString(),
                        Dikkat = readerIphone["Dikkat"].ToString(),
                        Kampanya = readerIphone["Kampanya"].ToString()
                    };
                    urunListesi.Add(urun);
                }
                readerIphone.Close();

                // Pass totalPages to the view
                ViewBag.TotalPages = totalPages;
                ViewBag.CurrentPage = page;
            }

            // HepsiBuradaAndroid için bağlantı ve sorgu
            using (SqlConnection connHepsi = new SqlConnection("Server=CFK\\SQLEXPRESS;Database=HepsiBurada;Trusted_Connection=True;"))
            {
                connHepsi.Open();

                // HepsiBuradaAndroid sorgusu (fiyatlı, filtrelenmiş ürün sayısını alıyoruz)
                string queryCountHepsi = "SELECT COUNT(*) FROM [dbo].[HepsiBuradaAndroid] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryCountHepsi += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryCountHepsi += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryCountHepsi += " AND Renk LIKE @searchRenk";

                SqlCommand cmdCountHepsi = new SqlCommand(queryCountHepsi, connHepsi);
                cmdCountHepsi.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdCountHepsi.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdCountHepsi.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");

                totalItems = (int)cmdCountHepsi.ExecuteScalar();

                // Total Pages calculation
                int totalPagesHepsi = (int)Math.Ceiling((double)totalItems / pageSize);

                // HepsiBuradaAndroid sorgusu (veritabanı sonuçları)
                string queryHepsiIphone = "SELECT [Id], [Marka], [Model], [Hafıza], [Renk], [EskiFiyat], [YeniFiyat], [Urunurl], [Urungorsel], [Satici], [Guncellemetarihi], [Stok], [Dikkat], [Kampanya] FROM [dbo].[HepsiBuradaAndroid] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryHepsiIphone += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryHepsiIphone += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryHepsiIphone += " AND Renk LIKE @searchRenk";

                // Sıralama
                if (sortOrder == "asc")
                {
                    queryHepsiIphone += " ORDER BY YeniFiyat ASC";
                }
                else if (sortOrder == "desc")
                {
                    queryHepsiIphone += " ORDER BY YeniFiyat DESC";
                }
                else
                {
                    queryHepsiIphone += " ORDER BY Guncellemetarihi DESC"; // Varsayılan sıralama
                }

                queryHepsiIphone += " OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                SqlCommand cmdHepsiIphone = new SqlCommand(queryHepsiIphone, connHepsi);
                cmdHepsiIphone.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@skip", skip);
                cmdHepsiIphone.Parameters.AddWithValue("@pageSize", pageSize);

                SqlDataReader readerHepsiIphone = cmdHepsiIphone.ExecuteReader();
                while (readerHepsiIphone.Read())
                {
                    Urun urun = new Urun
                    {
                        Id = Convert.ToInt32(readerHepsiIphone["Id"]),
                        Marka = readerHepsiIphone["Marka"].ToString(),
                        Model = readerHepsiIphone["Model"].ToString(),
                        Hafiza = readerHepsiIphone["Hafıza"].ToString(),
                        Renk = readerHepsiIphone["Renk"].ToString(),
                        EskiFiyat = readerHepsiIphone["EskiFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerHepsiIphone["EskiFiyat"]) : 0f,
                        YeniFiyat = readerHepsiIphone["YeniFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerHepsiIphone["YeniFiyat"]) : 0f,
                        Urunurl = readerHepsiIphone["Urunurl"].ToString(),
                        Urungorsel = readerHepsiIphone["Urungorsel"].ToString(),
                        Satici = readerHepsiIphone["Satici"].ToString(),
                        Stok = readerHepsiIphone["Stok"] != DBNull.Value ? readerHepsiIphone["Stok"].ToString() : string.Empty,
                        GuncellemeTarihi = readerHepsiIphone["Guncellemetarihi"].ToString(),
                        Dikkat = readerHepsiIphone["Dikkat"].ToString(),
                        Kampanya = readerHepsiIphone["Kampanya"].ToString()
                    };
                    urunListesi.Add(urun);
                }
                readerHepsiIphone.Close();

                // Pass totalPages to the view
                ViewBag.TotalPages = totalPagesHepsi;
                ViewBag.CurrentPage = page;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("Veritabanına bağlanırken hata oluştu: " + ex.Message);
            ViewBag.ErrorMessage = "Veritabanına bağlanırken bir hata oluştu. Lütfen tekrar deneyin.";
        }


        // Filtreleme formu için ViewData
        ViewData["SearchModel"] = searchModel;
        ViewData["SearchHafiza"] = searchHafiza;
        ViewData["SearchRenk"] = searchRenk;
        ViewData["SortOrder"] = sortOrder;

        // Ürünleri al ve filtrele
        ViewData["CurrentPage"] = page;

        return View(urunListesi);
    }


    public IActionResult Iphone(int page = 1, string searchModel = "", string searchHafiza = "", string searchRenk = "", string sortOrder = "")
    {
        int pageSize = 16; // Sayfa başına gösterilecek ürün sayısı
        int skip = (page - 1) * pageSize; // Sayfa numarasına göre kaç ürün atlanacak

        List<Urun> urunListesi = new List<Urun>();
        int totalItems = 0;

        try
        {
            using (SqlConnection conn = new SqlConnection("Server=CFK\\SQLEXPRESS;Database=trendyol;Trusted_Connection=True;"))
            {
                conn.Open();

                // TrendyolAndroid sorgusu (fiyatlı, filtrelenmiş ürün sayısını alıyoruz)
                string queryCount = "SELECT COUNT(*) FROM [dbo].[TrendyolIphone] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryCount += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryCount += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryCount += " AND Renk LIKE @searchRenk";

                SqlCommand cmdCount = new SqlCommand(queryCount, conn);
                cmdCount.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdCount.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdCount.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");

                totalItems = (int)cmdCount.ExecuteScalar();

                // Total Pages calculation
                int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                // TrendyolAndroid sorgusu (veritabanı sonuçları)
                string queryIphone = "SELECT [Id], [Marka], [Model], [Hafıza], [Renk], [EskiFiyat], [YeniFiyat], [Urunurl], [Urungorsel], [Satici], [Guncellemetarihi], [Stok], [Dikkat], [Kampanya] FROM [dbo].[TrendyolIphone] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryIphone += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryIphone += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryIphone += " AND Renk LIKE @searchRenk";

                // Sıralama
                if (sortOrder == "asc")
                {
                    queryIphone += " ORDER BY YeniFiyat ASC";
                }
                else if (sortOrder == "desc")
                {
                    queryIphone += " ORDER BY YeniFiyat DESC";
                }
                else
                {
                    queryIphone += " ORDER BY Guncellemetarihi DESC"; // Varsayılan sıralama
                }

                queryIphone += " OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                SqlCommand cmdIphone = new SqlCommand(queryIphone, conn);
                cmdIphone.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdIphone.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdIphone.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");
                cmdIphone.Parameters.AddWithValue("@skip", skip);
                cmdIphone.Parameters.AddWithValue("@pageSize", pageSize);

                SqlDataReader readerIphone = cmdIphone.ExecuteReader();
                while (readerIphone.Read())
                {
                    Urun urun = new Urun
                    {
                        Id = Convert.ToInt32(readerIphone["Id"]),
                        Marka = readerIphone["Marka"].ToString(),
                        Model = readerIphone["Model"].ToString(),
                        Hafiza = readerIphone["Hafıza"].ToString(),
                        Renk = readerIphone["Renk"].ToString(),
                        EskiFiyat = readerIphone["EskiFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerIphone["EskiFiyat"]) : 0f,
                        YeniFiyat = readerIphone["YeniFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerIphone["YeniFiyat"]) : 0f,
                        Urunurl = readerIphone["Urunurl"].ToString(),
                        Urungorsel = readerIphone["Urungorsel"].ToString(),
                        Satici = readerIphone["Satici"].ToString(),
                        Stok = readerIphone["Stok"] != DBNull.Value ? readerIphone["Stok"].ToString() : string.Empty,
                        GuncellemeTarihi = readerIphone["Guncellemetarihi"].ToString(),
                        Dikkat = readerIphone["Dikkat"].ToString(),
                        Kampanya = readerIphone["Kampanya"].ToString()
                    };
                    urunListesi.Add(urun);
                }
                readerIphone.Close();

                // Pass totalPages to the view
                ViewBag.TotalPages = totalPages;
                ViewBag.CurrentPage = page;

            }

            // HepsiBuradaAndroid için bağlantı ve sorgu
            using (SqlConnection connHepsi = new SqlConnection("Server=CFK\\SQLEXPRESS;Database=HepsiBurada;Trusted_Connection=True;"))
            {
                connHepsi.Open();

                // HepsiBuradaAndroid sorgusu (fiyatlı, filtrelenmiş ürün sayısını alıyoruz)
                string queryCountHepsi = "SELECT COUNT(*) FROM [dbo].[HepsiBuradaIphone] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryCountHepsi += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryCountHepsi += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryCountHepsi += " AND Renk LIKE @searchRenk";

                SqlCommand cmdCountHepsi = new SqlCommand(queryCountHepsi, connHepsi);
                cmdCountHepsi.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdCountHepsi.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdCountHepsi.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");

                totalItems = (int)cmdCountHepsi.ExecuteScalar();

                // Total Pages calculation
                int totalPagesHepsi = (int)Math.Ceiling((double)totalItems / pageSize);

                // HepsiBuradaAndroid sorgusu (veritabanı sonuçları)
                string queryHepsiIphone = "SELECT [Id], [Marka], [Model], [Hafıza], [Renk], [EskiFiyat], [YeniFiyat], [Urunurl], [Urungorsel], [Satici], [Guncellemetarihi], [Stok], [Dikkat], [Kampanya] FROM [dbo].[HepsiBuradaIphone] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryHepsiIphone += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryHepsiIphone += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryHepsiIphone += " AND Renk LIKE @searchRenk";

                // Sıralama
                if (sortOrder == "asc")
                {
                    queryHepsiIphone += " ORDER BY YeniFiyat ASC";
                }
                else if (sortOrder == "desc")
                {
                    queryHepsiIphone += " ORDER BY YeniFiyat DESC";
                }
                else
                {
                    queryHepsiIphone += " ORDER BY Guncellemetarihi DESC"; // Varsayılan sıralama
                }

                queryHepsiIphone += " OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                SqlCommand cmdHepsiIphone = new SqlCommand(queryHepsiIphone, connHepsi);
                cmdHepsiIphone.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@skip", skip);
                cmdHepsiIphone.Parameters.AddWithValue("@pageSize", pageSize);

                SqlDataReader readerHepsiIphone = cmdHepsiIphone.ExecuteReader();
                while (readerHepsiIphone.Read())
                {
                    Urun urun = new Urun
                    {
                        Id = Convert.ToInt32(readerHepsiIphone["Id"]),
                        Marka = readerHepsiIphone["Marka"].ToString(),
                        Model = readerHepsiIphone["Model"].ToString(),
                        Hafiza = readerHepsiIphone["Hafıza"].ToString(),
                        Renk = readerHepsiIphone["Renk"].ToString(),
                        EskiFiyat = readerHepsiIphone["EskiFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerHepsiIphone["EskiFiyat"]) : 0f,
                        YeniFiyat = readerHepsiIphone["YeniFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerHepsiIphone["YeniFiyat"]) : 0f,
                        Urunurl = readerHepsiIphone["Urunurl"].ToString(),
                        Urungorsel = readerHepsiIphone["Urungorsel"].ToString(),
                        Satici = readerHepsiIphone["Satici"].ToString(),
                        Stok = readerHepsiIphone["Stok"] != DBNull.Value ? readerHepsiIphone["Stok"].ToString() : string.Empty,
                        GuncellemeTarihi = readerHepsiIphone["Guncellemetarihi"].ToString(),
                        Dikkat = readerHepsiIphone["Dikkat"].ToString(),
                        Kampanya = readerHepsiIphone["Kampanya"].ToString()
                    };
                    urunListesi.Add(urun);
                }
                readerHepsiIphone.Close();

                // Pass totalPages to the view
                ViewBag.TotalPages = totalPagesHepsi;
                ViewBag.CurrentPage = page;
            }
            // HepsiBuradaAndroid için bağlantı ve sorgu
            using (SqlConnection connMedia = new SqlConnection("Server=CFK\\SQLEXPRESS;Database=mediamark;Trusted_Connection=True;"))
            {
                connMedia.Open();

                // HepsiBuradaAndroid sorgusu (fiyatlı, filtrelenmiş ürün sayısını alıyoruz)
                string queryCountHepsi = "SELECT COUNT(*) FROM [dbo].[mediamarkiphone] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryCountHepsi += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryCountHepsi += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryCountHepsi += " AND Renk LIKE @searchRenk";

                SqlCommand cmdCountHepsi = new SqlCommand(queryCountHepsi, connMedia);
                cmdCountHepsi.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdCountHepsi.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdCountHepsi.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");

                totalItems = (int)cmdCountHepsi.ExecuteScalar();

                // Total Pages calculation
                int totalPagesHepsi = (int)Math.Ceiling((double)totalItems / pageSize);

                // HepsiBuradaAndroid sorgusu (veritabanı sonuçları)
                string queryHepsiIphone = "SELECT [Id], [Marka], [Model], [Hafıza], [Renk], [EskiFiyat], [YeniFiyat], [Urunurl], [Urungorsel], [Satici], [Guncellemetarihi], [Stok], [Dikkat], [Kampanya] FROM [dbo].[mediamarkiphone] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryHepsiIphone += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryHepsiIphone += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryHepsiIphone += " AND Renk LIKE @searchRenk";

                // Sıralama
                if (sortOrder == "asc")
                {
                    queryHepsiIphone += " ORDER BY YeniFiyat ASC";
                }
                else if (sortOrder == "desc")
                {
                    queryHepsiIphone += " ORDER BY YeniFiyat DESC";
                }
                else
                {
                    queryHepsiIphone += " ORDER BY Guncellemetarihi DESC"; // Varsayılan sıralama
                }

                queryHepsiIphone += " OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                SqlCommand cmdHepsiIphone = new SqlCommand(queryHepsiIphone, connMedia);
                cmdHepsiIphone.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@skip", skip);
                cmdHepsiIphone.Parameters.AddWithValue("@pageSize", pageSize);

                SqlDataReader readerHepsiIphone = cmdHepsiIphone.ExecuteReader();
                while (readerHepsiIphone.Read())
                {
                    Urun urun = new Urun
                    {
                        Id = Convert.ToInt32(readerHepsiIphone["Id"]),
                        Marka = readerHepsiIphone["Marka"].ToString(),
                        Model = readerHepsiIphone["Model"].ToString(),
                        Hafiza = readerHepsiIphone["Hafıza"].ToString(),
                        Renk = readerHepsiIphone["Renk"].ToString(),
                        EskiFiyat = readerHepsiIphone["EskiFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerHepsiIphone["EskiFiyat"]) : 0f,
                        YeniFiyat = readerHepsiIphone["YeniFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerHepsiIphone["YeniFiyat"]) : 0f,
                        Urunurl = readerHepsiIphone["Urunurl"].ToString(),
                        Urungorsel = readerHepsiIphone["Urungorsel"].ToString(),
                        Satici = readerHepsiIphone["Satici"].ToString(),
                        Stok = readerHepsiIphone["Stok"] != DBNull.Value ? readerHepsiIphone["Stok"].ToString() : string.Empty,
                        GuncellemeTarihi = readerHepsiIphone["Guncellemetarihi"].ToString(),
                        Dikkat = readerHepsiIphone["Dikkat"].ToString(),
                        Kampanya = readerHepsiIphone["Kampanya"].ToString()
                    };
                    urunListesi.Add(urun);
                }
                readerHepsiIphone.Close();

                // Pass totalPages to the view
                ViewBag.TotalPages = totalPagesHepsi;
                ViewBag.CurrentPage = page;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("Veritabanına bağlanırken hata oluştu: " + ex.Message);
            ViewBag.ErrorMessage = "Veritabanına bağlanırken bir hata oluştu. Lütfen tekrar deneyin.";
        }


        // Filtreleme formu için ViewData
        ViewData["SearchModel"] = searchModel;
        ViewData["SearchHafiza"] = searchHafiza;
        ViewData["SearchRenk"] = searchRenk;
        ViewData["SortOrder"] = sortOrder;

        // Ürünleri al ve filtrele
        ViewData["CurrentPage"] = page;

        return View(urunListesi);
    }

    public IActionResult Tablet(int page = 1, string searchModel = "", string searchHafiza = "", string searchRenk = "", string sortOrder = "")
    {
        int pageSize = 16; // Sayfa başına gösterilecek ürün sayısı
        int skip = (page - 1) * pageSize; // Sayfa numarasına göre kaç ürün atlanacak

        List<Urun> urunListesi = new List<Urun>();
        int totalItems = 0;

        try
        {
            using (SqlConnection conn = new SqlConnection("Server=CFK\\SQLEXPRESS;Database=trendyol;Trusted_Connection=True;"))
            {
                conn.Open();

                // TrendyolAndroid sorgusu (fiyatlı, filtrelenmiş ürün sayısını alıyoruz)
                string queryCount = "SELECT COUNT(*) FROM [dbo].[TrendyolTablet] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryCount += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryCount += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryCount += " AND Renk LIKE @searchRenk";

                SqlCommand cmdCount = new SqlCommand(queryCount, conn);
                cmdCount.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdCount.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdCount.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");

                totalItems = (int)cmdCount.ExecuteScalar();

                // Total Pages calculation
                int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                // TrendyolAndroid sorgusu (veritabanı sonuçları)
                string queryIphone = "SELECT [Id], [Marka], [Model], [Hafıza], [Renk], [EskiFiyat], [YeniFiyat], [Urunurl], [Urungorsel], [Satici], [Guncellemetarihi], [Stok], [Dikkat], [Kampanya] FROM [dbo].[TrendyolTablet] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryIphone += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryIphone += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryIphone += " AND Renk LIKE @searchRenk";

                // Sıralama
                if (sortOrder == "asc")
                {
                    queryIphone += " ORDER BY YeniFiyat ASC";
                }
                else if (sortOrder == "desc")
                {
                    queryIphone += " ORDER BY YeniFiyat DESC";
                }
                else
                {
                    queryIphone += " ORDER BY Guncellemetarihi DESC"; // Varsayılan sıralama
                }

                queryIphone += " OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                SqlCommand cmdIphone = new SqlCommand(queryIphone, conn);
                cmdIphone.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdIphone.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdIphone.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");
                cmdIphone.Parameters.AddWithValue("@skip", skip);
                cmdIphone.Parameters.AddWithValue("@pageSize", pageSize);

                SqlDataReader readerIphone = cmdIphone.ExecuteReader();
                while (readerIphone.Read())
                {
                    Urun urun = new Urun
                    {
                        Id = Convert.ToInt32(readerIphone["Id"]),
                        Marka = readerIphone["Marka"].ToString(),
                        Model = readerIphone["Model"].ToString(),
                        Hafiza = readerIphone["Hafıza"].ToString(),
                        Renk = readerIphone["Renk"].ToString(),
                        EskiFiyat = readerIphone["EskiFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerIphone["EskiFiyat"]) : 0f,
                        YeniFiyat = readerIphone["YeniFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerIphone["YeniFiyat"]) : 0f,
                        Urunurl = readerIphone["Urunurl"].ToString(),
                        Urungorsel = readerIphone["Urungorsel"].ToString(),
                        Satici = readerIphone["Satici"].ToString(),
                        Stok = readerIphone["Stok"] != DBNull.Value ? readerIphone["Stok"].ToString() : string.Empty,
                        GuncellemeTarihi = readerIphone["Guncellemetarihi"].ToString(),
                        Dikkat = readerIphone["Dikkat"].ToString(),
                        Kampanya = readerIphone["Kampanya"].ToString()
                    };
                    urunListesi.Add(urun);
                }
                readerIphone.Close();

                // Pass totalPages to the view
                ViewBag.TotalPages = totalPages;
                ViewBag.CurrentPage = page;
            }

            // HepsiBuradaAndroid için bağlantı ve sorgu
            using (SqlConnection connHepsi = new SqlConnection("Server=CFK\\SQLEXPRESS;Database=HepsiBurada;Trusted_Connection=True;"))
            {
                connHepsi.Open();

                // HepsiBuradaAndroid sorgusu (fiyatlı, filtrelenmiş ürün sayısını alıyoruz)
                string queryCountHepsi = "SELECT COUNT(*) FROM [dbo].[HepsiBuradaTablet] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryCountHepsi += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryCountHepsi += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryCountHepsi += " AND Renk LIKE @searchRenk";

                SqlCommand cmdCountHepsi = new SqlCommand(queryCountHepsi, connHepsi);
                cmdCountHepsi.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdCountHepsi.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdCountHepsi.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");

                totalItems = (int)cmdCountHepsi.ExecuteScalar();

                // Total Pages calculation
                int totalPagesHepsi = (int)Math.Ceiling((double)totalItems / pageSize);

                // HepsiBuradaAndroid sorgusu (veritabanı sonuçları)
                string queryHepsiIphone = "SELECT [Id], [Marka], [Model], [Hafıza], [Renk], [EskiFiyat], [YeniFiyat], [Urunurl], [Urungorsel], [Satici], [Guncellemetarihi], [Stok], [Dikkat], [Kampanya] FROM [dbo].[HepsiBuradaTablet] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryHepsiIphone += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchHafiza))
                    queryHepsiIphone += " AND Hafıza LIKE @searchHafiza";
                if (!string.IsNullOrEmpty(searchRenk))
                    queryHepsiIphone += " AND Renk LIKE @searchRenk";

                // Sıralama
                if (sortOrder == "asc")
                {
                    queryHepsiIphone += " ORDER BY YeniFiyat ASC";
                }
                else if (sortOrder == "desc")
                {
                    queryHepsiIphone += " ORDER BY YeniFiyat DESC";
                }
                else
                {
                    queryHepsiIphone += " ORDER BY Guncellemetarihi DESC"; // Varsayılan sıralama
                }

                queryHepsiIphone += " OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                SqlCommand cmdHepsiIphone = new SqlCommand(queryHepsiIphone, connHepsi);
                cmdHepsiIphone.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@searchHafiza", "%" + searchHafiza + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@searchRenk", "%" + searchRenk + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@skip", skip);
                cmdHepsiIphone.Parameters.AddWithValue("@pageSize", pageSize);

                SqlDataReader readerHepsiIphone = cmdHepsiIphone.ExecuteReader();
                while (readerHepsiIphone.Read())
                {
                    Urun urun = new Urun
                    {
                        Id = Convert.ToInt32(readerHepsiIphone["Id"]),
                        Marka = readerHepsiIphone["Marka"].ToString(),
                        Model = readerHepsiIphone["Model"].ToString(),
                        Hafiza = readerHepsiIphone["Hafıza"].ToString(),
                        Renk = readerHepsiIphone["Renk"].ToString(),
                        EskiFiyat = readerHepsiIphone["EskiFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerHepsiIphone["EskiFiyat"]) : 0f,
                        YeniFiyat = readerHepsiIphone["YeniFiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerHepsiIphone["YeniFiyat"]) : 0f,
                        Urunurl = readerHepsiIphone["Urunurl"].ToString(),
                        Urungorsel = readerHepsiIphone["Urungorsel"].ToString(),
                        Satici = readerHepsiIphone["Satici"].ToString(),
                        Stok = readerHepsiIphone["Stok"] != DBNull.Value ? readerHepsiIphone["Stok"].ToString() : string.Empty,
                        GuncellemeTarihi = readerHepsiIphone["Guncellemetarihi"].ToString(),
                        Dikkat = readerHepsiIphone["Dikkat"].ToString(),
                        Kampanya = readerHepsiIphone["Kampanya"].ToString()
                    };
                    urunListesi.Add(urun);
                }
                readerHepsiIphone.Close();

                // Pass totalPages to the view
                ViewBag.TotalPages = totalPagesHepsi;
                ViewBag.CurrentPage = page;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("Veritabanına bağlanırken hata oluştu: " + ex.Message);
            ViewBag.ErrorMessage = "Veritabanına bağlanırken bir hata oluştu. Lütfen tekrar deneyin.";
        }


        // Filtreleme formu için ViewData
        ViewData["SearchModel"] = searchModel;
        ViewData["SearchHafiza"] = searchHafiza;
        ViewData["SearchRenk"] = searchRenk;
        ViewData["SortOrder"] = sortOrder;

        // Ürünleri al ve filtrele
        ViewData["CurrentPage"] = page;

        return View(urunListesi);
    }

    public IActionResult Laptop(int page = 1, string searchModel = "", string searchEkrankarti = "", string searchIslemci = "", string sortOrder = "")
    {
        int pageSize = 16; // Sayfa başına gösterilecek ürün sayısı
        int skip = (page - 1) * pageSize; // Sayfa numarasına göre kaç ürün atlanacak

        List<Laptopdata> urunListesi2 = new List<Laptopdata>();
        int totalItems = 0;

        try
        {
            using (SqlConnection conn = new SqlConnection("Server=CFK\\SQLEXPRESS;Database=trendyol;Trusted_Connection=True;"))
            {
                conn.Open();

                // TrendyolAndroid sorgusu (fiyatlı, filtrelenmiş ürün sayısını alıyoruz)
                string queryCount = "SELECT COUNT(*) FROM [dbo].[TrendyolLaptop] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryCount += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchEkrankarti))
                    queryCount += " AND EkranKarti LIKE @searchEkrankarti";
                if (!string.IsNullOrEmpty(searchIslemci))
                    queryCount += " AND islemciTipi LIKE @searchIslemci";

                SqlCommand cmdCount = new SqlCommand(queryCount, conn);
                cmdCount.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdCount.Parameters.AddWithValue("@searchEkrankarti", "%" + searchEkrankarti + "%");
                cmdCount.Parameters.AddWithValue("@searchIslemci", "%" + searchIslemci + "%");

                totalItems = (int)cmdCount.ExecuteScalar();

                // Total Pages calculation
                int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                // TrendyolAndroid sorgusu (veritabanı sonuçları)
                string queryIphone = "SELECT [Id], [Marka], [Model], [Ram], [Depolama], [islemciTipi],[islemciNesli], [islemciModeli], [EkranEbat], [EkranKarti], [KullanimAmaci], [Eskifiyat], [Yenifiyat], [Satici], [Urunurl], [Urungorsel], [Guncellemetarihi], [Dikkat], [Kampanya] FROM [dbo].[TrendyolLaptop] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryIphone += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchEkrankarti))
                    queryIphone += " AND EkranKarti LIKE @searchEkrankarti";
                if (!string.IsNullOrEmpty(searchIslemci))
                    queryIphone += " AND islemciTipi LIKE @searchIslemci";

                // Sıralama
                if (sortOrder == "asc")
                {
                    queryIphone += " ORDER BY Yenifiyat ASC";
                }
                else if (sortOrder == "desc")
                {
                    queryIphone += " ORDER BY Yenifiyat DESC";
                }
                else
                {
                    queryIphone += " ORDER BY Guncellemetarihi DESC"; // Varsayılan sıralama
                }

                queryIphone += " OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                SqlCommand cmdIphone = new SqlCommand(queryIphone, conn);
                cmdIphone.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdIphone.Parameters.AddWithValue("@searchEkrankarti", "%" + searchEkrankarti + "%");
                cmdIphone.Parameters.AddWithValue("@searchIslemci", "%" + searchIslemci + "%");

                cmdIphone.Parameters.AddWithValue("@skip", skip);
                cmdIphone.Parameters.AddWithValue("@pageSize", pageSize);

                SqlDataReader readerIphone = cmdIphone.ExecuteReader();
                while (readerIphone.Read())
                {
                    Laptopdata urun2 = new Laptopdata
                    {

                        Id = Convert.ToInt32(readerIphone["Id"]),
                        Marka = readerIphone["Marka"].ToString(),
                        Model = readerIphone["Model"].ToString(),
                        Ram = readerIphone["Ram"].ToString(),
                        Depolama = readerIphone["Depolama"].ToString(),
                        islemciTipi = readerIphone["islemciTipi"].ToString(),
                        islemciNesli = readerIphone["islemciNesli"].ToString(),
                        islemciModeli = readerIphone["islemciModeli"].ToString(),
                        EkranEbat = readerIphone["EkranEbat"].ToString(),
                        EkranKarti = readerIphone["EkranKarti"].ToString(),
                        KullanimAmaci = readerIphone["KullanimAmaci"].ToString(),
                        Eskifiyat = readerIphone["Eskifiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerIphone["Eskifiyat"]) : 0f,
                        Yenifiyat = readerIphone["Yenifiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerIphone["Yenifiyat"]) : 0f,
                        Urunurl = readerIphone["Urunurl"].ToString(),
                        Urungorsel = readerIphone["Urungorsel"].ToString(),
                        Satici = readerIphone["Satici"].ToString(),
                        GuncellemeTarihi = readerIphone["Guncellemetarihi"].ToString(),
                        Dikkat = readerIphone["Dikkat"].ToString(),
                        Kampanya = readerIphone["Kampanya"].ToString()
                    };
                    urunListesi2.Add(urun2);
                }
                readerIphone.Close();

                // Pass totalPages to the view
                ViewBag.TotalPages = totalPages;
                ViewBag.CurrentPage = page;
            }

            // HepsiBuradaAndroid için bağlantı ve sorgu
            using (SqlConnection connHepsi = new SqlConnection("Server=CFK\\SQLEXPRESS;Database=HepsiBurada;Trusted_Connection=True;"))
            {
                connHepsi.Open();

                // HepsiBuradaAndroid sorgusu (fiyatlı, filtrelenmiş ürün sayısını alıyoruz)
                string queryCountHepsi = "SELECT COUNT(*) FROM [dbo].[HepsiBuradaLaptop] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryCountHepsi += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchEkrankarti))
                    queryCountHepsi += " AND EkranKarti LIKE @searchEkrankarti";
                if (!string.IsNullOrEmpty(searchIslemci))
                    queryCountHepsi += " AND islemciTipi LIKE @searchIslemci";

                SqlCommand cmdCountHepsi = new SqlCommand(queryCountHepsi, connHepsi);
                cmdCountHepsi.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdCountHepsi.Parameters.AddWithValue("@searchEkrankarti", "%" + searchEkrankarti + "%");
                cmdCountHepsi.Parameters.AddWithValue("@searchIslemci", "%" + searchIslemci + "%");

                totalItems = (int)cmdCountHepsi.ExecuteScalar();

                // Total Pages calculation
                int totalPagesHepsi = (int)Math.Ceiling((double)totalItems / pageSize);

                // HepsiBuradaAndroid sorgusu (veritabanı sonuçları)
                string queryHepsiIphone = "SELECT [Id], [Marka], [Model], [Ram], [Depolama], [islemciTipi],[islemciNesli], [islemciModeli], [EkranEbat], [EkranKarti], [KullanimAmaci], [Eskifiyat], [Yenifiyat], [Satici], [Urunurl], [Urungorsel], [Guncellemetarihi], [Dikkat], [Kampanya] FROM [dbo].[HepsiBuradaLaptop] WHERE 1=1";

                if (!string.IsNullOrEmpty(searchModel))
                    queryHepsiIphone += " AND Model LIKE @searchModel";
                if (!string.IsNullOrEmpty(searchEkrankarti))
                    queryHepsiIphone += " AND EkranKarti LIKE @searchEkrankarti";
                if (!string.IsNullOrEmpty(searchIslemci))
                    queryHepsiIphone += " AND islemciTipi LIKE @searchIslemci";

                // Sıralama
                if (sortOrder == "asc")
                {
                    queryHepsiIphone += " ORDER BY YeniFiyat ASC";
                }
                else if (sortOrder == "desc")
                {
                    queryHepsiIphone += " ORDER BY YeniFiyat DESC";
                }
                else
                {
                    queryHepsiIphone += " ORDER BY Guncellemetarihi DESC"; // Varsayılan sıralama
                }

                queryHepsiIphone += " OFFSET @skip ROWS FETCH NEXT @pageSize ROWS ONLY";

                SqlCommand cmdHepsiIphone = new SqlCommand(queryHepsiIphone, connHepsi);
                cmdHepsiIphone.Parameters.AddWithValue("@searchModel", "%" + searchModel + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@searchEkrankarti", "%" + searchEkrankarti + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@searchIslemci", "%" + searchIslemci + "%");
                cmdHepsiIphone.Parameters.AddWithValue("@skip", skip);
                cmdHepsiIphone.Parameters.AddWithValue("@pageSize", pageSize);

                SqlDataReader readerHepsiIphone = cmdHepsiIphone.ExecuteReader();
                while (readerHepsiIphone.Read())
                {
                    Laptopdata urun2 = new Laptopdata
                    {
                        Id = Convert.ToInt32(readerHepsiIphone["Id"]),
                        Marka = readerHepsiIphone["Marka"].ToString(),
                        Model = readerHepsiIphone["Model"].ToString(),
                        Ram = readerHepsiIphone["Ram"].ToString(),
                        Depolama = readerHepsiIphone["Depolama"].ToString(),
                        islemciTipi = readerHepsiIphone["islemciTipi"].ToString(),
                        islemciNesli = readerHepsiIphone["islemciNesli"].ToString(),
                        islemciModeli = readerHepsiIphone["islemciModeli"].ToString(),
                        EkranEbat = readerHepsiIphone["EkranEbat"].ToString(),
                        EkranKarti = readerHepsiIphone["EkranKarti"].ToString(),
                        KullanimAmaci = readerHepsiIphone["KullanimAmaci"].ToString(),
                        Eskifiyat = readerHepsiIphone["Eskifiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerHepsiIphone["Eskifiyat"]) : 0f,
                        Yenifiyat = readerHepsiIphone["Yenifiyat"] != DBNull.Value ? (float)Convert.ToDecimal(readerHepsiIphone["Yenifiyat"]) : 0f,
                        Urunurl = readerHepsiIphone["Urunurl"].ToString(),
                        Urungorsel = readerHepsiIphone["Urungorsel"].ToString(),
                        Satici = readerHepsiIphone["Satici"].ToString(),
                        GuncellemeTarihi = readerHepsiIphone["Guncellemetarihi"].ToString(),
                        Dikkat = readerHepsiIphone["Dikkat"].ToString(),
                        Kampanya = readerHepsiIphone["Kampanya"].ToString()
                    };
                    urunListesi2.Add(urun2);
                }
                readerHepsiIphone.Close();

                // Pass totalPages to the view
                ViewBag.TotalPages = totalPagesHepsi;
                ViewBag.CurrentPage = page;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("Veritabanına bağlanırken hata oluştu: " + ex.Message);
            ViewBag.ErrorMessage = "Veritabanına bağlanırken bir hata oluştu. Lütfen tekrar deneyin.";
        }

        // Filtreleme formu için ViewData
        ViewData["SearchModel"] = searchModel;
        ViewData["SearchEkrankarti"] = searchEkrankarti;
        ViewData["SearchIslemci"] = searchIslemci;
        ViewData["SortOrder"] = sortOrder;

        // Ürünleri al ve filtrele
        ViewData["CurrentPage"] = page;

        return View(urunListesi2);
    }
}