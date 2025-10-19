namespace cimrim.Models
{
    public class Urun
    {
        public int Id { get; set; }
        public string UrunAdi { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public float EskiFiyat { get; set; }
        public float YeniFiyat { get; set; }
        public string Urunurl { get; set; }
        public string Urungorsel { get; set; }
        public string Satici { get; set; }
        public string Stok { get; set; }
        public string GuncellemeTarihi { get; set; }
        public string Dikkat { get; set; }
        public string Kampanya { get; set; }

        // Add the following properties
        public string Hafiza { get; set; }  // For memory size
        public string Renk { get; set; }    // For color
    }
}
