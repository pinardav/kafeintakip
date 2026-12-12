using System.Drawing.Text;

namespace KafeinTakip
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            GrupBagla(secimcayrengiacik, secimcayrengiorta, secimcayrengikoyu);
            GrupBagla(secimcayturusiyah, secimcayturubeyaz, secimcayturuyesil, secimcayturumatcha);
            GrupBagla(secimcekirdekturuarabica, secimcekirdekturuharman, secimcekirdektururobusta);
            GrupBagla(secimdemturucoldbrew, secimdemturufiltrekahve, secimdemturufrenchpress, secimdemturuinstantkahve);
            GrupBagla(secimespressosingleshot, secimespressodoubleshot, secimespressoristretto, secimespressolungo);
            GrupBagla(secimturkkahvesifincan, secimturkkahvesikupa);
        }
        private void GrupBagla(params CheckBox[] grup)
        {
            foreach (CheckBox kutu in grup)
            {
                kutu.CheckedChanged += (s, e) => TekSecimYap(kutu, grup);
            }
        }
        private void TekSecimYap(CheckBox secilen, params CheckBox[] grup)
        {
            if (!secilen.Checked) return;
            foreach (CheckBox kutu in grup)
            {
                if (kutu != secilen)
                    kutu.Checked = false;
            }
        }
        private Veritabani db = new Veritabani();
        private Kullanici? aktifKullanici;
        private void Form1_Load(object sender, EventArgs e)
        {
            db.VeritabaniHazirla();
            db.EskiKayitlariSil();
            TabloyuHazirla();
            GecmisiYenile();
            aktifKullanici = db.ProfilGetir();
            if (aktifKullanici == null) return;
            boygirdi.Value = (decimal)aktifKullanici.Boy;
            kilogirdi.Value = (decimal)aktifKullanici.Kilo;
            yasgirdi.Value = aktifKullanici.Yas;
            uykusaatigirdi.Text = aktifKullanici.UykuSaati;
            profilkadin.Checked = aktifKullanici.Cinsiyet;
            profilerkek.Checked = !aktifKullanici.Cinsiyet;
            profilsigara.Checked = aktifKullanici.Sigara;
            profilhamile.Checked = aktifKullanici.HamileHormon;
            profilhassasiyet.Checked = aktifKullanici.Hassasiyet;
            GostergeyiGuncelle();
        }
        private void TabloyuHazirla()
        {
            gecmistablosu.ReadOnly = false;
            gecmistablosu.RowHeadersVisible = false;
            tik.ReadOnly = false;
            tik.Width = 35;

            gecmistablosu.Columns.Add("Id", "Id");
            gecmistablosu.Columns["Id"].Visible = false;

            gecmistablosu.Columns.Add("Urun", "Ürün");
            gecmistablosu.Columns["Urun"].ReadOnly = true;
            gecmistablosu.Columns["Urun"].Width = 125;

            gecmistablosu.Columns.Add("Miktar", "Miktar");
            gecmistablosu.Columns["Miktar"].Width = 65;

            gecmistablosu.Columns.Add("Birim", "Birim");
            gecmistablosu.Columns["Birim"].ReadOnly = true;
            gecmistablosu.Columns["Birim"].Width = 60;

            gecmistablosu.Columns.Add("Kafein", "Kafein (mg)");
            gecmistablosu.Columns["Kafein"].ReadOnly = true;
            gecmistablosu.Columns["Kafein"].Width = 85;

            gecmistablosu.Columns.Add("Saat", "Saat");
            gecmistablosu.Columns["Saat"].Width = 65;
        }

        private void GecmisiYenile()
        {
            gecmistablosu.Rows.Clear();
            List<Veritabani.TuketimKaydi> kayitlar = db.TuketimleriGetir();

            foreach (Veritabani.TuketimKaydi kayit in kayitlar)
            {
                gecmistablosu.Rows.Add(
                    false,
                    kayit.Id,
                    kayit.UrunAdi,
                    kayit.Miktar,
                    kayit.Birim,
                    Math.Round(kayit.KafeinMg, 1),
                    kayit.SaatTarih.ToString("HH:mm")
                );
            }
        }
        private void secimtuketimkaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (aktifKullanici == null)
                {
                    MessageBox.Show("Önce profil bilgilerinizi kaydetmelisiniz.");
                    return;
                }

                TimeOnly saat;
                if (!TimeOnly.TryParseExact(secimtuketimsaatigirdi.Text, "HH:mm", out saat))
                {
                    MessageBox.Show("Tüketim saatini HH:mm formatında girin.");
                    return;
                }

                bool caySecildi = caymlgirdi.Value > 0 ||
                                  secimcayturusiyah.Checked || secimcayturuyesil.Checked ||
                                  secimcayturubeyaz.Checked || secimcayturumatcha.Checked ||
                                  secimcayrengiacik.Checked || secimcayrengiorta.Checked || secimcayrengikoyu.Checked;

                bool kahveSecildi = kahvedemturumlgirdi.Value > 0 ||
                                    secimdemturucoldbrew.Checked || secimdemturufiltrekahve.Checked ||
                                    secimdemturufrenchpress.Checked || secimdemturuinstantkahve.Checked ||
                                    secimespressosingleshot.Checked || secimespressodoubleshot.Checked ||
                                    secimespressoristretto.Checked || secimespressolungo.Checked ||
                                    secimturkkahvesifincan.Checked || secimturkkahvesikupa.Checked ||
                                    secimmokapotgirdi.Value > 0;

                bool cikolataSecildi = secimcikolatagramgirdi.Value > 0 || secimbitteryüzdesigirdi.Value > 0;

                int secimSayisi = 0;
                if (caySecildi) secimSayisi++;
                if (kahveSecildi) secimSayisi++;
                if (cikolataSecildi) secimSayisi++;

                if (secimSayisi == 0)
                {
                    MessageBox.Show("Lütfen bir ürün seçin.");
                    return;
                }

                if (secimSayisi > 1)
                {
                    MessageBox.Show("Aynı anda tek bir ürün kaydedebilirsiniz.");
                    return;
                }

                Secim secim;

                if (caySecildi)
                {
                    string cayTuru = "";
                    if (secimcayturusiyah.Checked) cayTuru = "siyah cay";
                    else if (secimcayturuyesil.Checked) cayTuru = "yesil cay";
                    else if (secimcayturubeyaz.Checked) cayTuru = "beyaz cay";
                    else if (secimcayturumatcha.Checked) cayTuru = "matcha";
                    else throw new ArgumentException("Çay türünü seçmelisiniz.");

                    string yogunluk = "";
                    if (secimcayrengiacik.Checked) yogunluk = "acik";
                    else if (secimcayrengiorta.Checked) yogunluk = "orta";
                    else if (secimcayrengikoyu.Checked) yogunluk = "koyu";
                    else throw new ArgumentException("Çay yoğunluğunu seçmelisiniz.");

                    (int id, double birimKafein, double carpan) = db.UrunBilgisiGetir(cayTuru, yogunluk);
                    secim = new Cay(id, cayTuru, "ml", (int)caymlgirdi.Value, birimKafein, carpan, saat.ToTimeSpan());
                }
                else if (kahveSecildi)
                {
                    string cekirdek = "";
                    if (secimcekirdekturuarabica.Checked) cekirdek = "arabica";
                    else if (secimcekirdekturuharman.Checked) cekirdek = "harman";
                    else if (secimcekirdektururobusta.Checked) cekirdek = "robusta";
                    else throw new ArgumentException("Çekirdek türünü seçmelisiniz.");

                    string urunAdi = "";
                    string birim = "";
                    int miktar = 0;

                    if (secimdemturucoldbrew.Checked)
                    {
                        urunAdi = "cold brew";
                        birim = "ml";
                        miktar = (int)kahvedemturumlgirdi.Value;
                    }
                    else if (secimdemturufiltrekahve.Checked)
                    {
                        urunAdi = "filtre kahve";
                        birim = "ml";
                        miktar = (int)kahvedemturumlgirdi.Value;
                    }
                    else if (secimdemturufrenchpress.Checked)
                    {
                        urunAdi = "french press";
                        birim = "ml";
                        miktar = (int)kahvedemturumlgirdi.Value;
                    }
                    else if (secimdemturuinstantkahve.Checked)
                    {
                        urunAdi = "instant kahve";
                        birim = "ml";
                        miktar = (int)kahvedemturumlgirdi.Value;
                    }
                    else if (secimespressosingleshot.Checked)
                    {
                        urunAdi = "single shot";
                        birim = "adet";
                        miktar = 1;
                    }
                    else if (secimespressodoubleshot.Checked)
                    {
                        urunAdi = "double shot";
                        birim = "adet";
                        miktar = 1;
                    }
                    else if (secimespressoristretto.Checked)
                    {
                        urunAdi = "ristretto";
                        birim = "adet";
                        miktar = 1;
                    }
                    else if (secimespressolungo.Checked)
                    {
                        urunAdi = "lungo";
                        birim = "adet";
                        miktar = 1;
                    }
                    else if (secimturkkahvesifincan.Checked)
                    {
                        urunAdi = "turk kahvesi fincan";
                        birim = "adet";
                        miktar = 1;
                    }
                    else if (secimturkkahvesikupa.Checked)
                    {
                        urunAdi = "turk kahvesi kupa";
                        birim = "adet";
                        miktar = 1;
                    }
                    else if (secimmokapotgirdi.Value > 0)
                    {
                        urunAdi = "moka pot";
                        birim = "adet";
                        miktar = (int)secimmokapotgirdi.Value;
                    }
                    else
                    {
                        throw new ArgumentException("Kahve demleme türünü seçmelisiniz.");
                    }

                    (int id, double birimKafein, double carpan) = db.UrunBilgisiGetir(urunAdi, cekirdek);
                    secim = new Kahve(id, urunAdi, birim, miktar, birimKafein, carpan, saat.ToTimeSpan());
                }
                else
                {
                    if (secimbitteryüzdesigirdi.Value <= 0)
                        throw new ArgumentException("Bitter yüzdesini girmelisiniz.");

                    (int id, double birimKafein, double _) = db.UrunBilgisiGetir("cikolata", "varsayılan");
                    double carpan = (double)secimbitteryüzdesigirdi.Value / 100.0;
                    secim = new Cikolata(id, "cikolata", "gram", (int)secimcikolatagramgirdi.Value, birimKafein, carpan, saat.ToTimeSpan());
                }

                db.TuketimKaydet(aktifKullanici.Id, secim);
                GecmisiYenile();
                GostergeyiGuncelle();
                secimkutusutemizle_Click(sender, e);
                MessageBox.Show(Math.Round(secim.KafeinHesapla(), 1) + " mg kafein kaydedildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }

        }

        private void girdituketimsaatisimdi_Click(object sender, EventArgs e)
        {
            secimtuketimsaatigirdi.Text = DateTime.Now.ToString("HH:mm");
        }

        private void secimkutusutemizle_Click(object sender, EventArgs e)
        {
            foreach (Control kontrol in secimkutusu.Controls)
            {
                if (kontrol is CheckBox cb) cb.Checked = false;
                else if (kontrol is NumericUpDown nud) nud.Value = 0;
            }
        }
        private void profilkutusukaydet_Click(object sender, EventArgs e)
        {
            try
            {
                Kullanici kisi = new Kullanici(
                    (double)boygirdi.Value,
                    (double)kilogirdi.Value,
                    (int)yasgirdi.Value,
                    profilkadin.Checked,
                    uykusaatigirdi.Text,
                    profilsigara.Checked,
                    profilhamile.Checked,
                    profilhassasiyet.Checked
                );
                db.ProfilKaydetVeyaGuncelle(kisi);
                aktifKullanici = db.ProfilGetir();
                GostergeyiGuncelle();
                MessageBox.Show("Bilgiler kaydedildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }

        }

        private void gecmiskutususecililerisil_Click(object sender, EventArgs e)
        {
            try
            {
                gecmistablosu.EndEdit();
                List<int> seciliIdler = new List<int>();

                foreach (DataGridViewRow satir in gecmistablosu.Rows)
                {
                    bool secili = Convert.ToBoolean(satir.Cells["tik"].Value);
                    if (secili)
                    {
                        int id = Convert.ToInt32(satir.Cells["Id"].Value);
                        seciliIdler.Add(id);
                    }
                }

                if (seciliIdler.Count == 0)
                {
                    MessageBox.Show("Silmek için en az bir kayıt seçmelisiniz.");
                    return;
                }

                db.TuketimleriSil(seciliIdler);
                GecmisiYenile();
                GostergeyiGuncelle();
                MessageBox.Show("Seçili kayıtlar silindi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void gecmiskutusuguncelle_Click(object? sender, EventArgs e)
        {
            try
            {
                gecmistablosu.EndEdit();
                List<Veritabani.TuketimKaydi> mevcutKayitlar = db.TuketimleriGetir();
                int guncellenenSayisi = 0;

                foreach (DataGridViewRow satir in gecmistablosu.Rows)
                {
                    int id = Convert.ToInt32(satir.Cells["Id"].Value);

                    double yeniMiktar;
                    if (!double.TryParse(Convert.ToString(satir.Cells["Miktar"].Value), out yeniMiktar) || yeniMiktar <= 0)
                        throw new ArgumentException("Tablodaki miktar değeri geçersiz.");

                    TimeOnly yeniSaat;
                    if (!TimeOnly.TryParseExact(Convert.ToString(satir.Cells["Saat"].Value), "HH:mm", out yeniSaat))
                        throw new ArgumentException("Tablodaki saat HH:mm formatında olmalıdır.");

                    foreach (Veritabani.TuketimKaydi eski in mevcutKayitlar)
                    {
                        if (eski.Id == id)
                        {
                            DateTime yeniSaatTarih = eski.SaatTarih.Date.Add(yeniSaat.ToTimeSpan());

                            if (yeniMiktar != eski.Miktar || yeniSaatTarih != eski.SaatTarih)
                            {
                                double yeniKafein = eski.KafeinMg * (yeniMiktar / eski.Miktar);
                                db.TuketimGuncelle(id, yeniMiktar, yeniSaatTarih, yeniKafein);
                                guncellenenSayisi++;
                            }
                            break;
                        }
                    }
                }

                GecmisiYenile();
                GostergeyiGuncelle();

                if (guncellenenSayisi > 0)
                    MessageBox.Show("Kayıtlar güncellendi.");
                else
                    MessageBox.Show("Herhangi bir değişiklik yapılmadı.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
        private void GostergeyiGuncelle()
        {
            if (aktifKullanici == null)
            {
                gostergemevcutmg.Text = "0 mg";
                gostergemaxmg.Text = "400 mg";
                gostergeonerimg.Text = "0 mg";
                gostergekahverengipanel.Width = 0;
                return;
            }

            double boyMetre = aktifKullanici.Boy / 100.0;
            double vki = aktifKullanici.Kilo / (boyMetre * boyMetre);

            double cinsiyetKatsayisi = aktifKullanici.Cinsiyet ? 0.0 : 1.0;
            double yagOrani = (1.20 * vki) + (0.23 * aktifKullanici.Yas) - (10.8 * cinsiyetKatsayisi) - 5.4;

            if (yagOrani < 5.0) yagOrani = 5.0;
            if (yagOrani > 60.0) yagOrani = 60.0;

            double yagsizKutle = aktifKullanici.Kilo * (1.0 - (yagOrani / 100.0));
            double temelLimit = yagsizKutle * 6.5;

            double kapasiteCarpani = 1.0;
            double tavan = 400.0;

            if (aktifKullanici.Yas < 18)
            {
                kapasiteCarpani = 0.5;
                tavan = 200.0;
            }
            else if (aktifKullanici.Yas > 65)
            {
                kapasiteCarpani = 0.75;
                tavan = 300.0;
            }

            if (aktifKullanici.HamileHormon)
            {
                kapasiteCarpani = kapasiteCarpani * 0.5;
                if (tavan > 200.0)
                    tavan = 200.0;
            }

            double maxKafein = temelLimit * kapasiteCarpani;
            if (maxKafein > tavan)
                maxKafein = tavan;

            double yariOmur = 5.0;
            if (aktifKullanici.Sigara)
                yariOmur = yariOmur * 0.5;
            if (aktifKullanici.Yas > 65)
                yariOmur = yariOmur * 1.25;
            if (aktifKullanici.HamileHormon)
                yariOmur = yariOmur * 1.80;

            double mevcutKafein = 0;
            List<Veritabani.TuketimKaydi> kayitlar = db.TuketimleriGetir();

            foreach (Veritabani.TuketimKaydi kayit in kayitlar)
            {
                double gecenSaat = (DateTime.Now - kayit.SaatTarih).TotalHours;
                if (gecenSaat < 0)
                    gecenSaat = 0;

                double kalanKafein = kayit.KafeinMg * Math.Pow(0.5, gecenSaat / yariOmur);
                mevcutKafein += kalanKafein;
            }

            TimeOnly uykuSaati = TimeOnly.ParseExact(aktifKullanici.UykuSaati, "HH:mm");
            DateTime suAn = DateTime.Now;
            DateTime uykuZamani = DateTime.Today.Add(uykuSaati.ToTimeSpan());

            if (uykuZamani <= suAn)
                uykuZamani = uykuZamani.AddDays(1);

            double uykuyaKalanSaat = (uykuZamani - suAn).TotalHours;
            double uykuEsigi = aktifKullanici.Hassasiyet ? 25.0 : 50.0;
            double azalmaOrani = Math.Pow(0.5, uykuyaKalanSaat / yariOmur);

            double uykuOnerisi = (uykuEsigi / azalmaOrani) - mevcutKafein;
            double gunlukKalan = maxKafein - mevcutKafein;

            if (gunlukKalan < uykuOnerisi)
                uykuOnerisi = gunlukKalan;

            if (uykuOnerisi < 0)
                uykuOnerisi = 0;

            gostergemevcutmg.Text = Math.Round(mevcutKafein) + " mg";
            gostergemaxmg.Text = Math.Round(maxKafein) + " mg";
            gostergeonerimg.Text = Math.Round(uykuOnerisi) + " mg";

            double dolulukYuzdesi = 0;
            if (maxKafein > 0)
                dolulukYuzdesi = (mevcutKafein / maxKafein) * 100.0;

            double barYuzdesi = dolulukYuzdesi;
            if (barYuzdesi > 100.0)
                barYuzdesi = 100.0;

            gostergekahverengipanel.Width = (int)(376 * (barYuzdesi / 100.0));
            gostergeuyariyazisi.Visible = (uykuOnerisi <= 0);
        }

        private void gecmiskutusuguncelle_Click_1(object sender, EventArgs e)
        {
            db.EskiKayitlariSil();
            GecmisiYenile();
            GostergeyiGuncelle();
        }

        private void profilkutususoru_Click(object sender, EventArgs e)
        {
            string mesaj =
        "Kafein takip uygulaması, gün içinde aldığınız ürünleri takip ederek kafein alımınızı takip etmenize yardım etmek için tasarlanmıştır.\n" +
        "(Bu uygulama, tıbbi tavsiye vermemekte olup, hesaplamaları ortalamaya göre yapmaktadır. Kesin hesaplamalar için doktorunuza danışınız.)\n\n" +
        "İnternette günlük kafein sınırımızın 400 mg olduğunu görmüşsünüzdür. Ancak bu yanlıştır. Kafein sınırı kişiden kişiye farklılık gösterir.\n" +
        "Sizden girmenizi istediğimiz veriler, bu sınırla direkt olarak bağlantılıdır. Kafein yağda çözünür. Boy kilo endeksi ve cinsiyet ile vücudunuzdaki yağ oranınızı hesaplarız.\n" +
        "Yaşınız, sigara kullanımınız ve hamilelik veya hormon tedavisi durumunuz ise kafeinin yarılanma ömrünü etkiler.\n" +
        "Kafeine hassasiyet durumunuz ise uyku vaktinize kadar kandaki azami kafein eşiğinizin varsayılandan daha düşük olarak kaydedilmesini sağlar.\n" +
        "Verilerinizi girip Kaydet'e bastıktan sonra ortadaki panelden kafein durumunuzu takip edebilirsiniz. Sağdaki panelden ürün girişi yapabilirsiniz.\n\n" +
        "Uygulamamızı kullandığınız için teşekkür eder, sağlıklı günler dileriz.";

            MessageBox.Show(mesaj, "Kafein Takip uygulamasına HOŞGELDİNİZ!!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void secimkutususoru_Click(object sender, EventArgs e)
        {
            string mesaj =
        "Hesaplamayı daha isabetli yapabilmek için ürünü nasıl kullandığınızı da hesaplarımıza dahil ettik. \n\n" +
        "Çay: İçtiğiniz çayın demini hesaplarımıza kattık.\n" +
        "Kahve: Kahve tüketiminizi girerken lütfen kahvenin üstüne eklediğiniz su veya sütü ayrı tutun.\n" +
        "Mesela latte için sadece kaç shot espresso konulduğunu girebilirsiniz.\n" +
        "Kahvenizin çekirdek türünü bilmiyorsanız, harman seçeneğini işaretleyebilirsiniz. Piyasada hazır satılan birçok kahve harmandır.\n" +
        "Çikolata tüketiminizin gramını bilmiyorsanız yediğiniz tabakadan yediğiniz kareleri oranlayarak hesap yapabilirsiniz.\n\n" +
        "Her seferinde tek bir girdi yapabilirsiniz. Yaptığınız girdiler 24 saat sonra kaybolur. \n" +
        "(Zaten kafein alımdan 24 saat sonra vücuttan atılmış olur.)\n" +
        "Girdilerinizi GEÇMİŞ isimli tablodan silebilirsiniz.";

            MessageBox.Show(mesaj, "Seçiminizi yaparken bilmeniz gerekenler", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }    
}
