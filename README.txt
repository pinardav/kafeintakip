KAFEİN TAKİP - C# DÖNEM PROJESİ

**1. PROJENİN AMACI**

Bu projede kullanıcıların günlük kafein tüketimlerini takip edebilecekleri bir masaüstü uygulaması geliştirdik. Kullanıcılar kişisel bilgilerini girebilir, tükettikleri ürünleri kaydedebilir ve geçmiş tüketimlerini inceleyebilir. Uygulama ayrıca kişisel bilgilere göre tahmini kafein kapasitesini ve vücutta kalan kafein miktarını hesaplar.

Projede C#, Windows Forms ve SQLite kullandık. Kodlarımızı paylaşmak ve birlikte çalışmak için Git ve GitHub kullandık.

**2. GÖREV DAĞILIMI**

**Veritabanı Tasarımı ve Kullanıcı Altyapısı (Nurgül)**

Projenin veritabanı ve kullanıcı bilgilerinin işlenmesi kısmında çalıştım. Uygulamada kullanılacak verilerin saklanması, gerektiğinde veritabanından alınması ve arayüzde kullanılabilmesi için gerekli altyapıyı hazırladım.

- Veritabanı tasarımı: Kullanıcılar, kategoriler, ürünler ve tüketimler olmak üzere dört tablodan oluşan SQLite veritabanını hazırladım. Tabloların sütunlarını, veri tiplerini ve anahtar yapılarını düzenledim.

- Ürün ve kategori verileri: Çay, kahve ve çikolata çeşitlerinin kafein değerlerini ve kategori çarpanlarını veritabanına ekledim. Böylece tüketim hesaplamalarında kullanılacak hazır verileri oluşturdum.

- Veritabanı bağlantısı ve işlemleri: VeritabaniTemel.cs ve Veritabani.cs dosyalarında veritabanı bağlantısı ve temel veri işlemleri için gerekli kodları hazırladım. Kullanıcı profilinin kaydedilmesi, güncellenmesi ve kayıtlı bilgilerin veritabanından alınması için metotlar yazdım.

- Kullanıcı sınıfı ve veri kontrolü: Kullanici.cs dosyasında kullanıcının boy, kilo, yaş, cinsiyet, uyku saati ve diğer kişisel bilgilerini tutan sınıfı hazırladım. Constructor, get ve set yapılarını kullanarak bilgilerin nesne üzerinden yönetilmesini sağladım. Boy, kilo ve yaşın geçerli değerler olması ve uyku saatinin doğru formatta girilmesi için kontroller ekledim.

- Test ve kod paylaşımı: Veritabanı işlemlerini ve kullanıcı sınıfını örnek verilerle kontrol etmek için Mac üzerinde ayrı bir Console test projesi hazırladım. Yazdığım kodları GitHub üzerinden paylaşarak Windows Forms arayüzünde kullanılabilmesi için gerekli altyapıyı sağladım.

**Arayüz Tasarımı, Hesaplamalar ve Uygulama Entegrasyonu (Pınar)**

Projenin Windows Forms arayüzü, kişisel hesaplamalar ve tüketim takibi kısmında çalıştım. Kullanıcının bilgilerini girebilmesi, tüketimlerini kaydedebilmesi ve hesaplama sonuçlarını görebilmesi için uygulamanın arayüzünü hazırladım ve veritabanı işlemlerini arayüze bağladım.

- Kullanıcı profili: Boy, kilo, yaş, cinsiyet, uyku saati, sigara kullanımı, hamilelik/hormon tedavisi ve kafein hassasiyeti bilgilerinin girilebildiği profil alanını oluşturdum. Hazırlanan veritabanı metotlarını kullanarak kayıtlı bilgilerin ekrana yüklenmesini ve değişikliklerin kaydedilmesini sağladım.

- Kişisel hesaplamalar: Kullanıcının boy, kilo, yaş ve cinsiyet bilgilerine göre vücut kitle indeksi (VKİ), tahmini yağ oranı ve yağsız vücut kütlesini hesaplayan kodları Form1.cs dosyasında yazdım. Temel kafein kapasitesini hesapladım ve kişisel faktörlere göre düzenledim. Kafein yarılanma ömrü hesaplamasını da uygulamaya ekledim.

- Tüketim girişi ve hesaplama: Çay için tür, yoğunluk ve miktar; kahve için çekirdek türü, demleme yöntemi ve porsiyon; çikolata için bitter yüzdesi ve gramaj seçeneklerini hazırladım. Secim.cs dosyasında ürün seçimlerine göre kafein miktarının hesaplanmasını sağladım.

- Tüketim kayıtları ve geçmişi: Veritabani.cs dosyasına TuketimKaydet ve TuketimleriGetir metotlarını ve TuketimKaydi sınıfını ekledim. Tüketim bilgilerinin veritabanına kaydedilmesini ve listelenmesini sağladım. Son 24 saatteki tüketimlerin gösterilmesi, kayıtların miktar veya saat bilgilerinin güncellenmesi ve silinmesi için arayüz işlemlerini hazırladım.

- Gösterge paneli: Vücutta kaldığı tahmin edilen kafein miktarını, kişisel kafein kapasitesine göre ilerleme çubuğundaki doluluk oranını ve uyku saatine kadar hesaplanan kalan kafein miktarını gösteren paneli oluşturdum. Hesaplama sonuçlarını arayüze bağladım.

- Kullanıcı kontrolleri ve bilgilendirme: Eksik veya hatalı veri girişlerinde uyarı veren mesajları ve uygulamanın kullanımını açıklayan bilgilendirme ekranlarını hazırladım.

**3. ORTAK ÇALIŞMALARIMIZ**

Projenin başında uygulamanın nasıl çalışacağını, veritabanında hangi bilgilerin tutulacağını ve kafein hesaplamalarının nasıl yapılacağını birlikte değerlendirdik. Yazdığımız kodları GitHub üzerinden paylaşarak veritabanı, hesaplamalar ve arayüzü aynı projede birleştirdik. Kodların uyumlu çalışması ve uygulamanın kontrol edilmesi ortak görevlerimizdi.

**4. NOT**

Bu proje eğitim amaçlı geliştirilmiştir. Uygulamadaki kafein kapasitesi, yarılanma ömrü ve vücutta kalan kafein miktarı gibi değerler tahmini hesaplamalardır. Sonuçlar tıbbi tavsiye veya kesin güvenli tüketim sınırı olarak değerlendirilmemelidir.