using System;
using System.IO;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using System.Globalization;
using KafeinTakip;

public class Veritabani : VeritabaniTemel
{
    private readonly string _dosyaYolu;
    private readonly string _klasorYolu;
    private readonly string _baglantiCumlesi;

    public Veritabani()
    {
        _klasorYolu = Path.Combine(
            AppContext.BaseDirectory, "database");

        _dosyaYolu = Path.Combine(_klasorYolu, "kafeintakip.db");

        _baglantiCumlesi = new SqliteConnectionStringBuilder
        {
            DataSource = _dosyaYolu,
            ForeignKeys = true,
            Mode = SqliteOpenMode.ReadWrite
        }.ToString();

    }

    public override void VeritabaniHazirla()
    {
        if (File.Exists(_dosyaYolu))
        {
            return;
        }
        Directory.CreateDirectory(_klasorYolu);
        string schema = File.ReadAllText(Path.Combine(_klasorYolu, "schema.sql"));
        string seed = File.ReadAllText(
            Path.Combine(_klasorYolu, "seed.sql"));

        string kurulumBaglantisi = new SqliteConnectionStringBuilder
        {
            DataSource = _dosyaYolu,
            ForeignKeys = true,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Pooling = false
        }.ToString();

        try
        {
            using (SqliteConnection baglanti = new SqliteConnection(kurulumBaglantisi))
            {
                baglanti.Open();

                using (SqliteTransaction transaction = baglanti.BeginTransaction())
                {
                    using (SqliteCommand komut = baglanti.CreateCommand())
                    {

                        komut.Transaction = transaction;

                        komut.CommandText = schema;
                        komut.ExecuteNonQuery();

                        komut.CommandText = seed;
                        komut.ExecuteNonQuery();

                        transaction.Commit();
                    }
                }
            }
        }

        catch
        {

            if (File.Exists(_dosyaYolu))
            {
                File.Delete(_dosyaYolu);
            }
            throw;
        }
    }

    public override void BaglantiTestEt()
    {
        using (SqliteConnection baglanti = new SqliteConnection(_baglantiCumlesi))
        {
            baglanti.Open();

            Console.WriteLine("Veritabani baglantiniz basarili");

        }
    }

    public void ProfilKaydetVeyaGuncelle(Kullanici kisi)
    {
        using (SqliteConnection baglanti = new SqliteConnection(_baglantiCumlesi))
        {
            baglanti.Open();
            string sorgu;

            using (SqliteCommand kontrol = new SqliteCommand("SELECT COUNT (*) FROM kullanicilar", baglanti))
            {
                int kayitSayisi = Convert.ToInt32(kontrol.ExecuteScalar());

                if (kayitSayisi == 0)
                {
                    sorgu = @"INSERT INTO kullanicilar
            (boy, kilo, yas, cinsiyet, uykusaati, sigara, hamilehormon, hassasiyet)
            VALUES
            (@boy, @kilo, @yas, @cinsiyet, @uykusaati, @sigara, @hamilehormon, @hassasiyet)";
                }
                else
                {

                    sorgu = @"UPDATE kullanicilar SET
                boy = @boy,
                kilo = @kilo,
                yas = @yas,
                cinsiyet = @cinsiyet,
                uykusaati = @uykusaati,
                sigara = @sigara,
                hamilehormon = @hamilehormon,
                hassasiyet = @hassasiyet
                WHERE id = (SELECT MIN(id) FROM kullanicilar)";
                }
            }
            using (SqliteCommand komut = new SqliteCommand(sorgu, baglanti))
            {
                komut.Parameters.AddWithValue("@boy", kisi.Boy);
                komut.Parameters.AddWithValue("@kilo", kisi.Kilo);
                komut.Parameters.AddWithValue("@yas", kisi.Yas);
                komut.Parameters.AddWithValue("@cinsiyet", kisi.Cinsiyet ? 1 : 0);
                komut.Parameters.AddWithValue("@uykusaati", kisi.UykuSaati);
                komut.Parameters.AddWithValue("@sigara", kisi.Sigara);
                komut.Parameters.AddWithValue("@hamilehormon", kisi.HamileHormon);
                komut.Parameters.AddWithValue("@hassasiyet", kisi.Hassasiyet);
                komut.ExecuteNonQuery();


            }

        }
    }
    public Kullanici? ProfilGetir()
    {
        using (SqliteConnection baglanti = new SqliteConnection(_baglantiCumlesi))
        {
            baglanti.Open();

            string sorgu = @"SELECT id, boy, kilo, yas, cinsiyet, uykusaati, sigara, hamilehormon, hassasiyet FROM kullanicilar
            ORDER by id LIMIT 1";

            using (SqliteCommand komut =
                new SqliteCommand(sorgu, baglanti))
            {
                using (SqliteDataReader okuyucu =
                    komut.ExecuteReader())
                {
                    if (okuyucu.Read())
                    {
                        Kullanici kisi = new Kullanici
                        (
                            okuyucu.GetDouble(1),
                            okuyucu.GetDouble(2),
                            okuyucu.GetInt32(3),
                            okuyucu.GetBoolean(4),
                            okuyucu.GetString(5),
                            okuyucu.GetBoolean(6),
                        okuyucu.GetBoolean(7),
                        okuyucu.GetBoolean(8)
                        );
                        kisi.Id = okuyucu.GetInt32(0);

                        return kisi;

                    }

                    return null;
                }
            }
        }
    }
    public int EskiKayitlariSil()
    {
        using (SqliteConnection baglanti = new SqliteConnection(_baglantiCumlesi))
        {
            baglanti.Open();

            string sorgu = @"DELETE FROM tuketimler
            WHERE saat_tarih <= datetime ('now', 'localtime', '-24 hours')";

            using (SqliteCommand komut = new SqliteCommand(sorgu, baglanti))
            {
                return komut.ExecuteNonQuery();
            }

        }
    }
    public int TuketimleriSil(List<int> seciliIdler)
    {
        using (SqliteConnection baglanti = new SqliteConnection(_baglantiCumlesi))
        {
            baglanti.Open();

            using (SqliteTransaction transaction =
                baglanti.BeginTransaction())
            {
                int silinenKayit = 0;

                foreach (int id in seciliIdler)
                {
                    string sorgu = "DELETE FROM tuketimler WHERE id = @id";

                    using (SqliteCommand komut =
                          new SqliteCommand(sorgu, baglanti))
                    {
                        komut.Transaction = transaction;
                        komut.Parameters.AddWithValue("@id", id);

                        silinenKayit += komut.ExecuteNonQuery();
                    }
                }

                transaction.Commit();

                return silinenKayit;
            }
        }
    }
    public int TuketimGuncelle(int id, double miktar, DateTime saatTarih, double kafeinMg)
    {
        if (!double.IsFinite(miktar) || miktar <= 0 || !double.IsFinite(kafeinMg) || kafeinMg <= 0)
        {
            throw new ArgumentException("Gecersiz tuketim degeri.");
        }
        using (SqliteConnection baglanti = new SqliteConnection(_baglantiCumlesi))
        {
            baglanti.Open();
            string sorgu = @"UPDATE tuketimler SET
            miktar = @miktar,
            saat_tarih = @saat,
            kafeinmg = @kafein
            WHERE id = @id";

            using (SqliteCommand komut = new SqliteCommand(sorgu, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                komut.Parameters.AddWithValue("@miktar", miktar);
                komut.Parameters.AddWithValue("@saat",
                saatTarih.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture));
                komut.Parameters.AddWithValue("@kafein", kafeinMg);

                return komut.ExecuteNonQuery();
            }

        }
    }

    public (int Id, double Birim, double Carpan) UrunBilgisiGetir(string urun, string kategori)
    {
        using (SqliteConnection baglanti = new SqliteConnection(_baglantiCumlesi))
        {
            baglanti.Open();

            string sorgu = @"SELECT u.id, u.birim, k.carpanlar
            FROM urunler u
            CROSS JOIN kategoriler k
            WHERE u.urun = @urun
            AND k.kategoriler = @kategori";

            using (SqliteCommand komut = new SqliteCommand(sorgu, baglanti))
            {
                komut.Parameters.AddWithValue("@urun", urun);
                komut.Parameters.AddWithValue("@kategori", kategori);

                using (SqliteDataReader okuyucu = komut.ExecuteReader())
                {
                    if (okuyucu.Read())
                    {
                        return (
                            okuyucu.GetInt32(0),
                            okuyucu.GetDouble(1),
                            okuyucu.GetDouble(2)
                        );
                    }
                    throw new ArgumentException("Urun veya kategori bulunamadi");

                }
            }

        }

    }
    public void TuketimKaydet(int kullaniciId, Secim secim)
    {
        double kafeinMg = secim.KafeinHesapla();
        if (!double.IsFinite(kafeinMg) || kafeinMg <= 0)
        {
            throw new ArgumentException("Geçersiz kafein değeri.");
        }

        DateTime saatTarih = DateTime.Today.Add(secim.TuketimSaati);
        if (saatTarih > DateTime.Now)
            saatTarih = saatTarih.AddDays(-1);

        using (SqliteConnection baglanti = new SqliteConnection(_baglantiCumlesi))
        {
            baglanti.Open();

            string sorgu = @"INSERT INTO tuketimler
                (kullanici_id, tuketilenurun, birim, miktar, kafeinmg, saat_tarih)
                VALUES
                (@kullaniciId, @urunId, @birim, @miktar, @kafein, @saat)";

            using (SqliteCommand komut = new SqliteCommand(sorgu, baglanti))
            {
                komut.Parameters.AddWithValue("@kullaniciId", kullaniciId);
                komut.Parameters.AddWithValue("@urunId", secim.UrunId);
                komut.Parameters.AddWithValue("@birim", secim.Birim);
                komut.Parameters.AddWithValue("@miktar", secim._miktar);
                komut.Parameters.AddWithValue("@kafein", kafeinMg);
                komut.Parameters.AddWithValue("@saat",
                    saatTarih.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));

                komut.ExecuteNonQuery();
            }
        }
    }

    public List<TuketimKaydi> TuketimleriGetir()
    {
        List<TuketimKaydi> liste = new List<TuketimKaydi>();

        using (SqliteConnection baglanti = new SqliteConnection(_baglantiCumlesi))
        {
            baglanti.Open();

            string sorgu = @"SELECT t.id, u.urun, t.miktar, t.birim, t.kafeinmg, t.saat_tarih
                FROM tuketimler t
                INNER JOIN urunler u ON t.tuketilenurun = u.id
                ORDER BY t.saat_tarih DESC";

            using (SqliteCommand komut = new SqliteCommand(sorgu, baglanti))
            {
                using (SqliteDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(new TuketimKaydi
                        {
                            Id = okuyucu.GetInt32(0),
                            UrunAdi = okuyucu.GetString(1),
                            Miktar = okuyucu.GetDouble(2),
                            Birim = okuyucu.GetString(3),
                            KafeinMg = okuyucu.GetDouble(4),
                            SaatTarih = DateTime.ParseExact(
                                okuyucu.GetString(5),
                                "yyyy-MM-dd HH:mm:ss",
                                CultureInfo.InvariantCulture)
                        });
                    }
                }
            }
        }

        return liste;
    }
    public class TuketimKaydi
    {
        public int Id { get; set; }
        public string UrunAdi { get; set; } = "";
        public double Miktar { get; set; }
        public string Birim { get; set; } = "";
        public double KafeinMg { get; set; }
        public DateTime SaatTarih { get; set; }
    }
}