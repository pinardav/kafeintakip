using System;
using System.Collections.Generic;
using System.Text;

namespace KafeinTakip
{
    public abstract class Secim //internal yerine public yazıldı çünkü projeye dışarıdan database ulaşacak. abstract ise sadece belirli nesnelerin üretilmesini sağlar
    {
        private int Miktar; //sayı ilk buraya gelir ve negatif kontrolü yapılır böylece veri korunur
        public int _miktar //sayı önce buraya gelir kontrol sağlandıktan sonra Miktar'a değer atılır
        {
            get { return Miktar; }
            set
            {
                if (value <= 0 || value > MaxSinir)
                    throw new ArgumentException($"Tüketim miktarı 1 ile {MaxSinir} arasında olmalıdır!");
                Miktar = value;
            }
        }
        public int UrunId { get; set; }
        public string UrunAdi { get; set; }
        public string Birim { get; set; }
        public double BirimKafein { get; set; }
        public TimeSpan TuketimSaati { get; set; }
        public double Carpan { get; set; }
        protected virtual int MaxSinir
        {
            get { return 500; }
        }
        protected Secim(int urunId, string urunAdi, string birim, int miktar, double birimKafein, double carpan, TimeSpan tuketimSaati)
        {
            UrunId = urunId;
            UrunAdi = urunAdi;
            Birim = birim;
            _miktar = miktar;
            BirimKafein = birimKafein;
            Carpan = carpan;
            TuketimSaati = tuketimSaati;
        }
        public virtual double KafeinHesapla()
        {
            return Carpan * BirimKafein * Miktar;
        }
    }
    public class Cay : Secim
    {
        public Cay(int urunId, string urunAdi, string birim, int miktar, double birimKafein, double carpan, TimeSpan tuketimSaati)
            : base(urunId, urunAdi, birim, miktar, birimKafein, carpan, tuketimSaati) { }
    }
    public class Kahve : Secim
    {
        protected override int MaxSinir
        {
            get { return UrunAdi?.ToLower() == "moka pot" ? 4 : 500; }
        }
        public Kahve(int urunId, string urunAdi, string birim, int miktar, double birimKafein, double carpan, TimeSpan tuketimSaati)
            : base(urunId, urunAdi, birim, miktar, birimKafein, carpan, tuketimSaati) { }
    }
    public class Cikolata : Secim
    {
        protected override int MaxSinir
        {
            get { return UrunAdi?.ToLower() == "cikolata" ? 100 : 500; }
        }
        public Cikolata(int urunId, string urunAdi, string birim, int miktar, double birimKafein, double carpan, TimeSpan tuketimSaati)
            : base(urunId, urunAdi, birim, miktar, birimKafein, carpan, tuketimSaati) { }
    }
}

