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
- Hazırlanan veritabanı metotlarını kullanarak kayıtlı bilgilerin ekrana yüklenmesini ve değişikliklerin kay