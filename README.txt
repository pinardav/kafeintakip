KAFEİN TAKİP - C# DÖNEM PROJESİ

1. PROJENİN AMACI

Bu projede kullanıcıların günlük kafein tüketimlerini takip edebilecekleri bir masaüstü uygulaması geliştirdik. Kullanıcılar kişisel bilgilerini girebilir, tükettikleri ürünleri kaydedebilir ve geçmiş tüketimlerini inceleyebilir. Uygulama ayrıca kişisel bilgilere göre tahmini kafein kapasitesini, kafein yarılanma ömrünü ve vücutta kalan kafein miktarını hesaplar.

Projede C#, Windows Forms, .NET 10 ve SQLite kullandık. Kodlarımızı paylaşmak ve birlikte çalışmak için Git ve GitHub kullandık.


2. GÖREV DAĞILIMI

VERİTABANI TASARIMI, KULLANICI ALTYAPISI VE PROJE TESTLERİ (NURGÜL)

Projenin veritabanı, kullanıcı bilgilerinin işlenmesi, farklı bilgisayarlarda çalıştırılması ve teslim dosyalarının hazırlanması kısımlarında çalıştım.

- Veritabanı tasarımı: Kullanıcılar, kategoriler, ürünler ve tüketimler olmak üzere dört tablodan oluşan SQLite veritabanını hazırladım. Tabloların sütunlarını, veri tiplerini ve anahtar yapılarını düzenledim. Veritabanının oluşturulması için schema.sql ve seed.sql dosyalarını hazırladım.

- Ürün ve kategori verileri: Çay, kahve ve çikolata çeşitlerinin kafein değerlerini ve kategori çarpanlarını veritabanına ekledim. Böylece tüketim hesaplamalarında kullanılacak hazır verileri oluşturdum.

- Veritabanı bağlantısı ve işlemleri: VeritabaniTemel.cs ve Veritabani.cs dosyalarında veritabanı bağlantısı ve temel veri işlemleri için gerekli kodları hazırladım. Kullanıcı profilinin kaydedilmesi, güncellenmesi ve kayıtlı bilgilerin veritabanından alınması için metotlar yazdım. SQL sorgularında parametreler kullandım.

- Kullanıcı sınıfı ve veri kontrolü: Kullanici.cs dosyasında kullanıcının kişisel bilgilerini tutan sınıfı hazırladım. Constructor, get ve set yapılarını kullanarak bilgilerin nesne üzerinden yönetilmesini sağladım. Boy, kilo ve yaşın geçerli değerler olması ve uyku saatinin doğru formatta girilmesi için kontroller ekledim.

- Test ve kod paylaşımı: MacBook kullandığım için Windows Forms arayüzünü doğrudan çalıştıramadım. Bu nedenle veritabanı işlemlerini ve kullanıcı sınıfını kontrol etmek için ayrı bir Console test projesi hazırladım. Yazdığım kodları GitHub üzerinden paylaşarak Windows Forms projesinde kullanılmasını sağladım.

- NuGet paketleri ve derleme sorunları: Projenin farklı bilgisayarlarda açılması sırasında karşılaştığımız NuGet ve Release derleme sorunlarını araştırdım. Bu sorunların nedenini anlamak ve çözüm bulmak için yapay zekâ desteği aldım. Yapay zekânın yardımıyla NuGet.Config dosyasını oluşturarak paket kaynağını ve otomatik paket geri yükleme ayarlarını düzenledim. .NET 10 ve SQLite paket sürümünü değiştirmeden Debug ve Release derlemelerini temizleyip tekrar test ettim. Her iki derlemeyi de 0 hata ile tamamladım.

- Paketleme ve uyumluluk testleri: Projeyi gereksiz derleme dosyalarından ve bilgisayarıma özel dosyalardan arındırarak temiz bir kaynak kod ZIP'i hazırladım. Hazırladığım paketleri farklı Windows bilgisayarlarında test ettirdim. Ayrıca Visual Studio gerektirmeyen bir uygulama paketi oluşturarak alternatif çalıştırma yöntemini denedim. Teslim için kaynak kodların bulunduğu sade proje paketini hazırladım.


ARAYÜZ TASARIMI, HESAPLAMALAR VE UYGULAMA ENTEGRASYONU (PINAR)

Projenin Windows Forms arayüzü, kişisel hesaplamalar ve tüketim takibi kısmında çalıştım. Kullanıcının bilgilerini girebilmesi, tüketimlerini kaydedebilmesi ve hesaplama sonuçlarını görebilmesi için uygulamanın arayüzünü hazırladım ve veritabanı işlemlerini arayüze bağladım.

- Kullanıcı profili: Boy, kilo, yaş, cinsiyet, uyku saati, sigara kullanımı, hamilelik/hormon tedavisi ve kafein hassasiyeti bilgilerinin girilebildiği profil alanını oluşturdum. Hazırlanan veritabanı metotlarını kullanarak kayıtlı bilgilerin ekrana yüklenmesini ve değişikliklerin kaydedilmesini sağladım.

- Kişisel hesaplamalar: Kullanıcının boy, kilo, yaş ve cinsiyet bilgilerine göre vücut kitle indeksi (VKİ), tahmini yağ oranı ve yağsız vücut kütlesini hesaplayan kodları Form1.cs dosyasında yazdım. Temel kafein kapasitesini hesapladım ve kişisel faktörlere göre düzenledim. Kafein yarılanma ömrü hesaplamasını da uygulamaya ekledim.

- Tüketim girişi ve hesaplama: Çay için tür, yoğunluk ve miktar; kahve için çekirdek türü, demleme yöntemi ve porsiyon; çikolata için bitter yüzdesi ve gramaj seçeneklerini hazırladım. Secim.cs dosyasında ürün seçimlerine göre kafein miktarının hesaplanmasını sağladım.

- Tüketim kayıtları ve geçmişi: Veritabani.cs dosyasına TuketimKaydet ve TuketimleriGetir metotlarını ve TuketimKaydi sınıfını ekledim. Tüketim bilgilerinin veritabanına kaydedilmesini ve listelenmesini sağladım. Tüketim geçmişinin gösterilmesi, kayıtların miktar veya saat bilgilerinin güncellenmesi ve silinmesi için arayüz işlemlerini hazırladım.

- Gösterge paneli: Vücutta kaldığı tahmin edilen kafein miktarını, kişisel kafein kapasitesine göre ilerleme çubuğundaki doluluk oranını ve uyku saatine kadar hesaplanan kalan kafein miktarını gösteren paneli oluşturdum. Hesaplama sonuçlarını arayüze bağladım.

- Kullanıcı kontrolleri ve bilgilendirme: Eksik veya hatalı veri girişlerinde uyarı veren mesajları hazırladım. Soru işareti butonlarına uygulamanın nasıl kullanılacağını ve hesaplamaların çalışma mantığını açıklayan bilgilendirme ekranları ekledim.

- Test ve hata düzeltmeleri: Uygulamayı Windows üzerinde çalıştırarak arayüzü, butonları ve hesaplamaları test ettim. Tüketim saatlerinin tarih ile eşleştirilmesi ve hesaplama sırasında karşılaşılan mantık hataları üzerinde çalıştım.


3. ORTAK ÇALIŞMALARIMIZ

Projenin başında uygulamanın nasıl çalışacağını, veritabanında hangi bilgilerin tutulacağını ve kafein hesaplamalarının nasıl yapılacağını birlikte değerlendirdik.

Farklı işletim sistemleri kullandığımız için kodlarımızı GitHub üzerinden paylaşarak veritabanı, hesaplamalar ve arayüzü aynı projede birleştirdik.

Uygulamanın farklı bilgisayarlarda açılmasını ve çalışmasını test ettik. Karşılaştığımız hataları birlikte değerlendirerek çözüm yolları araştırdık.


4. KULLANILAN TEKNOLOJİLER

- C#
- .NET 10
- Windows Forms
- SQLite
- Microsoft.Data.Sqlite (NuGet)
- Visual Studio
- Visual Studio Code
- Git ve GitHub


5. KURULUM VE ÇALIŞTIRMA

Projenin Windows işletim sisteminde çalıştırılması gerekmektedir.

Gerekli geliştirme ortamı:

- Visual Studio 2026 veya .NET 10'u destekleyen daha güncel bir Visual Studio sürümü
- .NET 10 SDK
- .NET Masaüstü Geliştirme (Desktop Development) bileşeni

Projeyi çalıştırmak için:

1. İndirilen ZIP dosyasına sağ tıklayıp Özellikler bölümünü açın. Genel sekmesinde "Engellemeyi kaldır" seçeneği varsa ve dosyanın kaynağına güveniyorsanız bu seçeneği işaretleyip uygulayın.

2. ZIP dosyasını tamamen bir klasöre çıkartın.

3. KafeinTakip.slnx dosyasını Visual Studio ile açın.

4. NuGet paketlerinin geri yüklenmesini bekleyin. İlk açılışta gerekli paketlerin indirilmesi için internet bağlantısı gerekebilir.

5. Ctrl + Shift + B tuşlarıyla projeyi derleyin.

6. F5 tuşuyla uygulamayı çalıştırın.

NuGet paketlerinin kaynağını ve otomatik geri yükleme ayarlarını belirlemek için NuGet.Config dosyası projeye eklenmiştir.

Windows tarafından Form1.resx veya Resources.resx dosyalarının engellenmesi durumunda, güvenilen ZIP dosyasının güvenlik engelini kaldırıp yeniden çıkartabilirsiniz.

Teslim dosyasına gereksiz bin, obj, EXE ve DLL dosyaları eklenmemiştir. Gerekli derleme dosyaları Visual Studio tarafından oluşturulacaktır.


6. NOT

Bu proje eğitim amaçlı geliştirilmiştir. Uygulamadaki kafein kapasitesi, yarılanma ömrü ve vücutta kalan kafein miktarı gibi değerler tahmini hesaplamalardır. Sonuçlar tıbbi tavsiye veya kesin güvenli tüketim sınırı olarak değerlendirilmemelidir.
PROJENİN AÇILMAMASI DURUMUNDA

Proje farklı Windows bilgisayarlarında test edilmiştir. Bazı bilgisayarlarda Windows güvenlik engeli, NuGet paketlerinin geri yüklenmemesi veya derleme sorunları nedeniyle uygulama ilk açılışta çalışmayabilir.

Bu durumda aşağıdaki adımları sırasıyla uygulayın:

1. ZIP dosyasına sağ tıklayın ve Özellikler bölümünü açın.
2. Genel sekmesinin altında "Engellemeyi kaldır (Unblock)" seçeneği varsa ve dosyanın kaynağına güveniyorsanız işaretleyip Uygula ve Tamam butonlarına basın.
3. ZIP dosyasını tamamen bir klasöre çıkartın.
4. KafeinTakip.slnx dosyasını Visual Studio ile açın.
5. Solution Explorer (Çözüm Gezgini) bölümünde Solution'a sağ tıklayıp "Restore NuGet Packages" seçeneğine basın.
6. Üst menüde Build (Derle) bölümünden "Clean Solution" seçeneğine basın.
7. Ardından aynı menüden "Build Solution" seçeneğine basarak projeyi derleyin.
8. Derleme tamamlandıktan sonra Debug menüsünden "Start Debugging" seçeneğine basın veya F5 tuşunu kullanarak uygulamayı çalıştırın.

Bu adımlar farklı bir Windows bilgisayarında uygulanmış ve uygulamanın başarıyla açıldığı görülmüştür.