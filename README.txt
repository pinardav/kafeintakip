# KAFEİN TAKİP - C# DÖNEM PROJESİ

2026-2027 Güz Dönemi

**Proje Ekibi**
- Nurgül Çırak
- Pınar Davulcu

---

## 1. PROJENİN AMACI

Bu projede kullanıcıların günlük kafein tüketimlerini takip edebilecekleri bir masaüstü uygulaması geliştirdik.

Kullanıcılar kişisel bilgilerini girebilir, tükettikleri ürünleri kaydedebilir ve geçmiş tüketimlerini inceleyebilir. Uygulama ayrıca kişisel bilgilere göre tahmini kafein kapasitesini, kafein yarılanma ömrünü ve vücutta kalan kafein miktarını hesaplar.

Projede C#, Windows Forms, .NET 10 ve SQLite kullandık. Kodlarımızı paylaşmak ve birlikte çalışmak için Git ve GitHub kullandık.

## 2. UYGULAMANIN ÖZELLİKLERİ

- Kullanıcı profili oluşturma ve güncelleme
- Kişisel bilgilere göre tahmini kafein kapasitesi hesaplama
- Çay, kahve ve çikolata tüketimlerini kaydetme
- Ürün özelliklerine göre kafein miktarı hesaplama
- Kafein yarılanma ömrünü ve vücutta kalan tahmini kafein miktarını hesaplama
- Tüketim geçmişini görüntüleme ve seçili kayıtları silme
- Güncelle butonu ile geçen süreye göre kafein hesaplamalarını yenileme
- 24 saati dolan tüketim kayıtlarını kaldırma
- Uyku saatine göre tahmini hesaplamalar yapma
- Görsel kafein göstergesi ve uyarı sistemi
- Uygulama içi yardım ve bilgilendirme ekranları
- Ekran görüntüleriyle desteklenen PDF kullanım kılavuzu

## 3. GÖREV DAĞILIMI

### 3.1. NURGÜL ÇIRAK

Veritabanı Tasarımı, Kullanıcı Altyapısı, Proje Testleri ve Dokümantasyon

Projenin veritabanı, kullanıcı bilgilerinin işlenmesi, farklı bilgisayarlarda çalıştırılması, dokümantasyonu ve teslim dosyalarının hazırlanması kısımlarında çalıştım.

**Veritabanı tasarımı**

- Kullanıcılar, kategoriler, ürünler ve tüketimler olmak üzere dört tablodan oluşan SQLite veritabanını hazırladım.
- Tabloların sütunlarını, veri tiplerini ve anahtar yapılarını düzenledim.
- Veritabanının oluşturulması için schema.sql ve seed.sql dosyalarını hazırladım.

**Ürün ve kategori verileri**

- Çay, kahve ve çikolata çeşitlerinin kafein değerlerini veritabanına ekledim.
- Kategori çarpanlarını oluşturdum.
- Tüketim hesaplamalarında kullanılacak hazır verileri hazırladım.

**Veritabanı bağlantısı ve işlemleri**

- VeritabaniTemel.cs ve Veritabani.cs dosyalarında veritabanı bağlantısı ve temel veri işlemleri için gerekli kodları hazırladım.
- Kullanıcı profilinin kaydedilmesi, güncellenmesi ve kayıtlı bilgilerin veritabanından alınması için metotlar yazdım.
- SQL sorgularında parametreler kullandım.

**Kullanıcı sınıfı ve veri kontrolü**

- Kullanici.cs dosyasında kullanıcının kişisel bilgilerini tutan sınıfı hazırladım.
- Constructor, get ve set yapılarını kullanarak bilgilerin nesne üzerinden yönetilmesini sağladım.
- Boy, kilo ve yaş değerlerinin geçerliliği ile uyku saatinin doğru formatta girilmesi için kontroller ekledim.

**Test ve kod paylaşımı**

- MacBook kullandığım için Windows Forms arayüzünü doğrudan çalıştıramadım. Bu nedenle veritabanı işlemlerini ve kullanıcı sınıfını kontrol etmek için ayrı bir Console test projesi hazırladım.
- Yazdığım kodları GitHub üzerinden paylaşarak Windows Forms projesinde kullanılmasını sağladım.

**NuGet paketleri ve derleme sorunları**

- Projenin farklı bilgisayarlarda açılması sırasında karşılaştığımız NuGet ve Release derleme sorunlarını araştırdım.
- Sorunların nedenini anlamak ve çözüm bulmak için yapay zekâ desteği aldım.
- Yapay zekânın yardımıyla NuGet.Config dosyasını oluşturarak paket kaynağını ve otomatik paket geri yükleme ayarlarını düzenledim.
- .NET 10 ve SQLite paket sürümünü değiştirmeden Debug ve Release derlemelerini temizleyip tekrar test ettim.
- Pınar'ın son kod değişikliklerinden sonra Debug ve Release derlemelerini yeniden gerçekleştirdim. Her iki derleme de 0 hata ve 9 uyarı ile başarıyla tamamlandı.

**Paketleme ve uyumluluk testleri**

- Projeyi gereksiz derleme dosyalarından ve bilgisayarıma özel dosyalardan arındırarak temiz bir kaynak kod ZIP'i hazırladım.
- Hazırladığım paketleri farklı Windows bilgisayarlarında test ettirdim.
- Visual Studio gerektirmeyen bir uygulama paketi oluşturarak alternatif çalıştırma yöntemini denedim.
- Teslim için kaynak kodların bulunduğu sade proje paketini hazırladım.
- Git archive komutuyla yalnızca Git tarafından takip edilen proje dosyalarını paketledim.
- Hazırlanan ZIP dosyasının içeriğini kontrol ettim ve dosya bütünlüğü testini gerçekleştirdim.

**Dokümantasyon ve kullanım kılavuzu**

- Uygulamanın programlama bilgisi olmayan kullanıcılar tarafından da anlaşılabilmesi için 11 sayfalık bir kullanım kılavuzu hazırladım.
- Kullanım kılavuzunun kapak tasarımını, sayfa düzenini ve açıklama metinlerini hazırladım.
- Uygulamanın gerçek ekran görüntülerini kullanarak özelliklerini adım adım açıkladım.
- Örnek tüketim kaydı, profil oluşturma, geçmiş kayıtların yönetilmesi ve kafein gösterge panelinin kullanımı gibi işlemleri belgeledim.
- Kullanım kılavuzunu PDF formatına dönüştürerek proje dosyalarına ekledim.
- README dosyasında görev dağılımını, kurulum adımlarını ve karşılaşılabilecek sorunların çözüm yollarını düzenledim.

### 3.2. PINAR DAVULCU

Arayüz Tasarımı, Hesaplamalar ve Uygulama Entegrasyonu

Projenin Windows Forms arayüzü, kişisel hesaplamalar ve tüketim takibi kısmında çalıştım. Kullanıcının bilgilerini girebilmesi, tüketimlerini kaydedebilmesi ve hesaplama sonuçlarını görebilmesi için uygulamanın arayüzünü hazırladım ve veritabanı işlemlerini arayüze bağladım.

**Kullanıcı profili**

- Boy, kilo, yaş, cinsiyet, uyku saati, sigara kullanımı, hamilelik/hormon tedavisi ve kafein hassasiyeti bilgilerinin girilebildiği profil alanını oluşturdum.
- Hazırlanan veritabanı metotlarını kullanarak kayıtlı bilgilerin ekrana yüklenmesini ve değişikliklerin kaydedilmesini sağladım.

**Kişisel hesaplamalar**

- Kullanıcının boy, kilo, yaş ve cinsiyet bilgilerine göre vücut kitle indeksi (VKİ), tahmini yağ oranı ve yağsız vücut kütlesini hesaplayan kodları Form1.cs dosyasında yazdım.
- Temel kafein kapasitesini hesapladım ve kişisel faktörlere göre düzenledim.
- Kafein yarılanma ömrü hesaplamasını uygulamaya ekledim.

**Tüketim girişi ve hesaplama**

- Çay için tür, yoğunluk ve miktar seçeneklerini hazırladım.
- Kahve için çekirdek türü, demleme yöntemi ve porsiyon seçeneklerini hazırladım.
- Çikolata için bitter yüzdesi ve gramaj seçeneklerini hazırladım.
- Secim.cs dosyasında ürün seçimlerine göre kafein miktarının hesaplanmasını sağladım.

**Tüketim kayıtları ve geçmişi**

- Veritabani.cs dosyasına TuketimKaydet ve TuketimleriGetir metotlarını ve TuketimKaydi sınıfını ekledim.
- Tüketim bilgilerinin veritabanına kaydedilmesini ve listelenmesini sağladım.
- Tüketim geçmişinin gösterilmesi ve seçili kayıtların silinmesi için arayüz işlemlerini hazırladım.
- Güncelle butonuyla 24 saati dolan tüketim kayıtlarının EskiKayitlariSil metodu aracılığıyla kaldırılmasını sağladım.
- GostergeyiGuncelle metodu ile geçen süreye göre vücutta kalan tahmini kafein miktarının yeniden hesaplanmasını sağladım.

**Gösterge paneli**

- Vücutta kaldığı tahmin edilen kafein miktarını gösteren paneli oluşturdum.
- Kişisel kafein kapasitesine göre ilerleme çubuğundaki doluluk oranının gösterilmesini sağladım.
- Uyku saatine kadar hesaplanan kalan kafein miktarını ve hesaplama sonuçlarını arayüze bağladım.

**Kullanıcı kontrolleri ve bilgilendirme**

- Eksik veya hatalı veri girişlerinde uyarı veren mesajları hazırladım.
- Soru işareti butonlarına uygulamanın nasıl kullanılacağını ve hesaplamaların çalışma mantığını açıklayan bilgilendirme ekranları ekledim.

**Test ve hata düzeltmeleri**

- Uygulamayı Windows üzerinde çalıştırarak arayüzü, butonları ve hesaplamaları test ettim.
- Tüketim saatlerinin tarih ile eşleştirilmesi ve hesaplama sırasında karşılaşılan mantık hataları üzerinde çalıştım.
- Projenin son kaynak kodlarını yapay zekâ desteğiyle kontrol ederek uygulamanın işlevleri ile dokümantasyon arasındaki uyumu değerlendirdim.

## 4. ORTAK ÇALIŞMALARIMIZ

- Proje fikrini ve uygulamanın çalışma mantığını belirledik.
- Veritabanında hangi bilgilerin tutulacağını birlikte değerlendirdik.
- Kafein hesaplamalarında kullanılacak formüller ve kişisel faktörler üzerinde çalıştık.
- Farklı işletim sistemleri kullandığımız için kodlarımızı GitHub üzerinden paylaşarak veritabanı, hesaplamalar ve arayüzü aynı projede birleştirdik.
- Uygulamanın farklı bilgisayarlarda açılmasını ve çalışmasını test ettik.
- Karşılaştığımız hataları birlikte değerlendirerek çözüm yolları araştırdık.
- Teslim öncesinde kaynak kodları, kullanım kılavuzunu ve README dosyasını gözden geçirdik.

## 5. KULLANILAN TEKNOLOJİLER

- C#
- .NET 10
- Windows Forms
- SQLite
- Microsoft.Data.Sqlite (NuGet)
- Visual Studio
- Visual Studio Code
- Git ve GitHub

## 6. KULLANIM KILAVUZU

Uygulamanın kullanımını açıklayan, gerçek ekran görüntüleriyle desteklenmiş bir PDF kullanım kılavuzu hazırlanmıştır.

Kılavuzun içeriği:

- Projenin amacı ve uygulamanın genel görünümü
- Kullanıcı profili oluşturma
- Ürün seçimi ve tüketim girişi
- Örnek tüketim kaydı ve geçmiş takibi
- Kafein hesaplamalarının güncellenmesi
- Tüketim kayıtlarının silinmesi
- Kafein gösterge paneli ve uyarı sistemi
- Bilgilendirme ve yardım ekranları
- Sonuç

**Dosya adı:** KafeinTakip_KullanimKilavuzu.pdf

**Dosya konumu:** Proje ana klasörü

**Hazırlayan:** Nurgül Çırak

### Güncelle butonunun işlevi

Güncelle butonu, geçmiş tablosundaki kayıtların miktar veya saat bilgilerini değiştirmek için kullanılmaz.

Bu butona basıldığında 24 saati dolan tüketim kayıtları kaldırılır ve geçen süreye göre vücutta kalan tahmini kafein miktarı yeniden hesaplanarak gösterge paneli güncellenir.

Yanlış girilen tüketim kayıtları silinebilir ve doğru bilgilerle yeniden oluşturulabilir.

## 7. KURULUM VE ÇALIŞTIRMA

Uygulamanın Windows işletim sisteminde çalıştırılması gerekmektedir.

### Gerekli geliştirme ortamı

- Visual Studio 2026 veya .NET 10'u destekleyen daha güncel bir Visual Studio sürümü
- .NET 10 SDK
- .NET Masaüstü Geliştirme (Desktop Development) bileşeni

### Projeyi çalıştırma adımları

1. İndirilen ZIP dosyasına sağ tıklayıp Özellikler bölümünü açın.
2. Genel sekmesinde "Engellemeyi kaldır" seçeneği varsa ve dosyanın kaynağına güveniyorsanız bu seçeneği işaretleyip uygulayın.
3. ZIP dosyasını tamamen bir klasöre çıkartın.
4. KafeinTakip.slnx dosyasını Visual Studio ile açın.
5. NuGet paketlerinin geri yüklenmesini bekleyin. İlk açılışta gerekli paketlerin indirilmesi için internet bağlantısı gerekebilir.
6. Ctrl + Shift + B tuşlarıyla projeyi derleyin.
7. F5 tuşuyla uygulamayı çalıştırın.

NuGet paketlerinin kaynağını ve otomatik geri yükleme ayarlarını belirlemek için NuGet.Config dosyası projeye eklenmiştir.

Teslim dosyasına gereksiz bin, obj, EXE ve DLL dosyaları eklenmemiştir. Gerekli derleme dosyaları Visual Studio tarafından oluşturulacaktır.

## 8. KARŞILAŞILABİLECEK SORUNLAR VE ÇÖZÜMLERİ

Proje farklı Windows bilgisayarlarında test edilmiştir. Bazı bilgisayarlarda Windows güvenlik engeli, ağ kısıtlamaları, NuGet paketlerinin geri yüklenmemesi veya derleme sorunları nedeniyle uygulama ilk açılışta çalışmayabilir.

### Windows güvenlik engeli

Windows tarafından Form1.resx veya Resources.resx dosyalarının engellenmesi durumunda:

1. ZIP dosyasına sağ tıklayıp Özellikler bölümünü açın.
2. Genel sekmesinin altında "Engellemeyi kaldır (Unblock)" seçeneği varsa ve dosyanın kaynağına güveniyorsanız işaretleyin.
3. Uygula ve Tamam butonlarına basın.
4. ZIP dosyasını yeniden bir klasöre çıkartın.

### NuGet ve derleme sorunları

1. KafeinTakip.slnx dosyasını Visual Studio ile açın.
2. Solution Explorer (Çözüm Gezgini) bölümünde Solution'a sağ tıklayıp "Restore NuGet Packages" seçeneğine basın.
3. Üst menüde Build (Derle) bölümünden "Clean Solution" seçeneğine basın.
4. Ardından aynı menüden "Build Solution" seçeneğine basarak projeyi derleyin.
5. Derleme tamamlandıktan sonra Debug menüsünden "Start Debugging" seçeneğine basın veya F5 tuşunu kullanın.

Bu adımlar farklı bir Windows bilgisayarında uygulanmış ve uygulamanın başarıyla açıldığı görülmüştür.

### İnternet bağlantısı ve ağ kısıtlamaları

Kurumsal ağ, okul ağı veya güvenlik duvarı nedeniyle NuGet sunucularına erişim sağlanamıyorsa paketlerin geri yüklenmesi başarısız olabilir.

Bu durumda güvenilir ve NuGet sunucularına erişime izin veren alternatif bir internet bağlantısı kullanılabilir. Kurumsal ağlarda gerektiğinde ağ yöneticisinden destek alınmalıdır.

Güvenlik duvarının veya diğer bilgisayar güvenlik sistemlerinin tamamen devre dışı bırakılması gerekli değildir.

## 9. SONUÇ

Kafein Takip projesiyle günlük hayatta sıkça tüketilen kafeinli ürünlerin daha kolay takip edilebilmesini amaçladık.

Kullanıcıların kişisel özelliklerini, tüketim bilgilerini ve uyku saatini dikkate alan bir masaüstü uygulaması geliştirdik. Uygulamanın sade bir arayüze sahip olmasını ve teknik bilgi gerektirmeden kullanılabilmesini hedefledik.

Projenin geliştirilmesi sırasında C# programlama, nesne yönelimli programlama, veritabanı yönetimi, Windows Forms arayüz tasarımı, hata ayıklama, GitHub üzerinden ortak çalışma ve yazılım dokümantasyonu konularında deneyim kazandık.

## 10. ÖNEMLİ NOT

Bu proje eğitim amaçlı geliştirilmiştir.

Uygulamadaki kafein kapasitesi, yarılanma ömrü ve vücutta kalan kafein miktarı gibi değerler tahmini hesaplamalara dayanmaktadır. Sonuçlar tıbbi tavsiye veya kesin güvenli tüketim sınırı olarak değerlendirilmemelidir.

Uygulamadaki 24 saatlik kayıt kaldırma işlemi, tüketim geçmişinin yönetilmesi için kullanılan bir yazılım kuralıdır. Kafeinin her kullanıcıda 24 saat içerisinde tamamen vücuttan atıldığı anlamına gelmez.

---

Kafein Takip | 2026-2027 Güz Dönemi

Nurgül Çırak & Pınar Davulcu
