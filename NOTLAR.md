# Poliçe Takip geliştirme notları

## Görev 1 – Tarih filtresi ve listeleme

“En geç” alanında 16 Kasım'ı seçince saat bilgisi `00:00` geliyordu. Eski koşul, o gün içinde başlayan poliçeleri dışarıda bırakıyordu. Üst sınırı ertesi günün başlangıcı olarak hesaplayıp `<` ile karşılaştırdım. Böylece 16 Kasım'ın tamamı dahil oluyor, 17 Kasım saat 00.00'da başlayan poliçe ise listeye girmiyor.

İlk `ToList()` bütün poliçeleri belleğe alıyordu. Filtreleri ve sıralamayı sorguya ekleyip `ToList()` çağrısını en sona taşıdım. Ekranda kayıt güncellemediğim için `AsNoTracking()` kullandım. Örnek veride 16 Kasım ve Kasko filtreleri birlikte seçildiğinde SQLite'tan 60 poliçe yerine yalnızca bir poliçe geliyor.

## Görev 2 – Yenileme teklifi

Poliçe numarasını ve branşı veritabanından okuyup sigorta servisine HTTP ile gönderdim. Servis adresini `SigortaServisi:BaseUrl` ayarından alıyorum. XML yanıtını `XmlSerializer` ile okuyup başarılı teklifin istenen poliçeye ait olduğunu ve gerekli alanları kontrol ediyorum. Teklifi veritabanına kaydetmiyorum.

HTTP 200 döndüğünde bile teklif reddedilebildiği için XML'deki `Basarili` alanına da bakıyorum. Ret durumunda şirketin ilettiği nedeni gösteriyorum. Servis hatası, bağlantı sorunu, geçersiz yanıt ve zaman aşımı için ayrı mesajlar var. Ekranın hazırlanmasına da zaman kalması için beklemeyi 4,5 saniyeyle sınırlandırdım.

Geliştirme ortamında uygulamayı `http` profiliyle çalıştırıp tarayıcıda `/Police/Teklif/2?senaryo=basarili` adresini açarak başarılı teklifi görebilirsin. Diğer senaryoları denemek için `senaryo` değerini `red`, `hata` veya `yavas` olarak değiştirebilirsin.

## Daha fazla zamanım olsaydı

Poliçe listesine sayfalama eklerdim. Tarih sınırlarını ve bozuk XML gibi servis yanıtlarını da her değişiklikte otomatik çalışacak testlere dahil ederdim.

---

## GÖREV 1.1

Mevcut poliçe filtreleme ekranından başlangıç tarihi (en geç) olarak 16.11.2026 tarihini gönderdim. Saat bilgisi girmediğim için değer backend'e 16.11.2026 00:00:00 olarak geldi. Debug ederken bu tarihe küçük eşit kontrolü yapıldığını, yalnızca 2 kayıt geldiğini ve 16 Kasım'ın diğer saatlerindeki poliçelerin gelmediğini fark ettim.

Sorunu çözmek için ilk aklıma gelen, .Date kullanarak sadece tarih kısımlarını karşılaştırmaktı. Ancak AI'a danıştığımda indeks performansı açısından aşağıdaki yöntemi önerdi.

```csharp
var bitisSiniri = bitis.Value.Date.AddDays(1);
```

Öneriyi doğrudan uygulamadan önce neden bu yöntemi tercih etmem gerektiğini sordum. Veritabanındaki sütuna .Date uygulamanın indeks kullanımını olumsuz etkileyebileceğini öğrendim. Bu yüzden bitiş tarihine bir gün ekleyip < operatörüyle karşılaştırma yapmayı tercih ettim.

Başlangıç tarihinde ise böyle bir problem oluşmuyor. Çünkü zaten günün başlangıç saati geliyor ve büyük eşit kontrolü sayesinde o günün tamamı filtreye dahil ediliyor.

## GÖREV 1.2

Görev 1’in ikinci problemi ise gördüğüm üzere filtreleme yapılan bir ekranda tüm verilerin DB’den çekilip RAM’e yüklenmesiydi. İlk olarak ToList() yapmadan filtreleme işlemlerini gerçekleştirip en son ToList() yaparsam filtrelemeyi DB tarafında yapmış olacağımı ve böylece performans kazanacağımı düşündüm.

İlk bakışta metodun dönüş tipini değiştirmek aklıma gelmemişti. AI’a danıştığımda async Task yapısını kullanmamı da önerdi. Veritabanından cevap beklerken thread’i meşgul etmemek adına mantıklı bir yaklaşım olduğunu düşündüm. Ancak biraz daha sorguladığımda SQLite sağlayıcısının gerçek asenkron veritabanı I/O işlemlerini desteklemediğini öğrendim. Bu yüzden mevcut action’ı senkron yapıda bırakmayı tercih ettim.

Ayrıca AsNoTracking() kullandım. Entity Framework Core, varsayılan olarak veritabanından çektiğimiz nesneler üzerinde yapılan değişiklikleri takip ediyor. Ben bu ekranda verileri sadece listelemek amacıyla kullandığım için böyle bir takibe ihtiyaç duymadım.

Asıl sorgunun çalıştığı yer ise 42. satırdaki ToList() metodu. Böylece tüm verileri belleğe alıp sonrasında filtrelemek yerine, filtreleme ve sıralama işlemlerini DB tarafında gerçekleştirerek sadece ihtiyacım olan verileri çekmiş oldum.

## GÖREV 2

### Yenileme Teklifi Entegrasyonu

Örnek API endpoint'i

```http
GET http://localhost:5080/mock-sigorta/teklif?policeNo=PLC-2026-0001&brans=Kasko
```

Sürecin ilerleyişini kafamda şöyle düşündüm. Kullanıcı Yenileme Teklifi Al butonuna bastığında PoliceController'a bir istek düşecek. Veritabanından ilgili poliçeyi bulacağım ve sonrasında SigortaService üzerinden ilgili endpoint'e istek göndereceğim. Gelen cevabı C# nesnesine dönüştürüp ViewModel aracılığıyla ekranda kullanıcıya sunacağım.

İlk olarak servisin nasıl çalıştığını anlamak adına README içerisinde verilen endpoint'leri test ettim. Dönen XML cevaplarını inceledim ve bunlara karşılık gelecek bir model oluşturulması gerektiğini düşündüm.

Servis bizden iki parametre istiyor. Bunlar poliçe numarası ve branş bilgisi.

Bu işlemleri nasıl daha düzenli ve sürdürülebilir bir yapıda gerçekleştirebileceğimi AI'a danıştım. Bana aşağıdaki yapıyı önerdi. Mevcut proje için uygun olduğunu düşündüğümden bu yapı üzerinden ilerledim.

| Dosya | Sorumluluğu |
| --- | --- |
| ISigortaService.cs | Servisin hangi metotları sunacağını belirlemek |
| SigortaService.cs | API isteği, XML okuma ve hata yönetimi |
| TeklifCevap.cs | API'den dönen XML verisini karşılamak |
| TeklifViewModel.cs | Ekranda gösterilecek bilgileri taşımak |
| PoliceController.cs | Poliçeyi bulmak ve servisi çağırmak |
| Teklif.cshtml | Teklif sonucunu göstermek |
| Program.cs | Servis ve HttpClient yapılandırması |

### Neden interface kullandım?

Controller'ın doğrudan servis implementasyonuna bağımlı olmasını azaltmak istedim. İleride farklı bir sigorta servisine geçilmesi gerekirse mevcut interface üzerinden farklı bir implementasyon oluşturabilirim.

Ayrıca test aşamasında gerçek sigorta servisine istek göndermek istemediğim durumlarda örneğin SigortaTestService adında bir sınıf oluşturup Dependency Injection yapılandırmasını değiştirerek testlerimi gerçekleştirebilirim.

### Neden HttpClient kullandım?

Sigorta şirketinin sunduğu API'ye HTTP isteği gönderebilmek için .NET'in kendi içerisinde bulunan HttpClient sınıfını kullandım.

HttpClient kullanımını araştırırken her istek için yeni bir nesne oluşturmanın ileride bağlantı yönetimi açısından problemlere neden olabileceğini öğrendim. Bu yüzden Program.cs içerisinde AddHttpClient ile yapılandırma yapıldı.

Servisin adresini de doğrudan kod içerisine yazmak yerine appsettings.json içerisinden okuyacak şekilde ayarladım. Böylece ileride servis adresi değişirse sadece ilgili ayarı değiştirmem yeterli olacak.

### ISigortaService'in DI kaydı nerede?

`Program.cs` dosyasına baktığımda ilk olarak `AddScoped<ISigortaService, SigortaService>()` gibi bir kayıt aradım. Göremeyince AI'a DI kaydını nerede yaptığımızı sordum. Meğer `AddHttpClient<ISigortaService, SigortaService>(...)` ile hem `HttpClient` ayarlarını yapıyor hem de servisi DI'a kaydediyormuşuz. Bu yüzden ayrıca `AddScoped` yazmamıza gerek kalmıyor.

Bu kayıt varsayılan olarak `Transient` olduğu için DI'dan her `ISigortaService` istendiğinde yeni bir `SigortaService` nesnesi oluşturuluyor. Burada merak ettiğim bir diğer konu da her seferinde yeni bir bağlantı açılıp açılmadığıydı. Yeni bir `HttpClient` oluşturulsa bile `IHttpClientFactory` sayesinde aynı handler'ın ve bağlantı havuzunun tekrar kullanılabildiğini öğrendim.

### Neden `[FromServices]` kullandık?

İlk başta AI'a neden `SigortaService`'i de `AppDbContext` gibi constructor üzerinden inject etmediğini sordum. Daha önce `[FromServices]` kullanımına pek denk gelmemiştim. O da aradaki farkı bizim projedeki action'lar üzerinden anlattı.

`AppDbContext`'i listeleme, detay ve teklif alma işlemlerinin hepsinde kullanıyoruz. `SigortaService`'e ise sadece teklif alırken ihtiyacımız var. Constructor üzerinden inject etseydik kullanıcı sadece poliçe listesini veya detayını açtığında da `SigortaService` nesnesi oluşturulacaktı.

`Teklif` action'ında `[FromServices] ISigortaService sigortaService` yazdığımızda ASP.NET Core bu servisi sadece o action çalıştırılacağı zaman DI'dan alıyor. Constructor üzerinden de yapabilirdik ama servisi tek bir yerde kullandığımız için bu yöntem bana daha mantıklı geldi.

### Neden async/await kullandım?

Görev 1'de SQLite sağlayıcısının gerçek asenkron veritabanı I/O işlemlerini desteklemediğini öğrendiğim için senkron yapı üzerinden ilerlemiştim.

Bu görevde ise harici bir API'ye HTTP isteği gönderdiğim için async/await kullandım. Sigorta şirketinin sunucusundan cevap gelmesini beklerken thread'i gereksiz yere meşgul etmek istemedim.

### XML verisini nasıl işledim?

Servisten dönen XML verisini C# nesnesine dönüştürmek için deserialization işlemi gerçekleştirdim. Bunun için .NET'in kendi içerisinde bulunan XmlSerializer sınıfını kullandım.

Dönen XML'e karşılık olarak TeklifCevap modelini oluşturdum.

Burada bazı property'leri nullable olarak tanımladım. Çünkü servisten başarılı ve başarısız sonuç döndüğünde gelen XML içerisindeki alanların farklı olduğunu gördüm.

Örneğin teklif reddedildiğinde teklif numarası veya brüt prim bilgisi gelmiyor. Bunların yerine hata kodu ve hata mesajı geliyor.

### Hata yönetimini nasıl gerçekleştirdim?

Servisi incelerken dikkatimi çeken noktalardan biri HTTP 200 dönmesine rağmen teklifin başarısız olabilmesiydi.

Bu yüzden ilk olarak HTTP isteğinin başarılı olup olmadığını kontrol ettim. Ardından XML içerisindeki Basarili alanını kontrol ederek teklifin gerçekten üretilip üretilmediğini belirledim.

Servisin karşıma çıkarabileceği farklı senaryoları da ayrı ayrı ele aldım.

| Senaryo | Nasıl ele aldım? |
| --- | --- |
| Başarılı teklif | Teklif bilgilerini ekranda gösterdim. |
| Teklif reddi | Sigorta şirketinden dönen ret nedenini gösterdim. |
| HTTP 500 | Kullanıcıya servis hatası mesajı gösterdim. |
| Bağlantı problemi | Servise ulaşılamadığını belirttim. |
| Geçersiz XML | Gelen cevabın işlenemediğini belirttim. |
| Zaman aşımı | Beklemeyi iptal ederek kullanıcıyı bilgilendirdim. |

Ayrıca teknik hataları ILogger aracılığıyla loglayarak kullanıcıya daha anlaşılır mesajlar göstermeyi tercih ettim.

### Neden CancellationToken kullandım?

README içerisinde kullanıcının 5 saniyeden fazla beklememesi gerektiği belirtilmişti. Mock servisini incelediğimde ise yavaş cevap senaryosunda 8 saniye beklediğini gördüm.

Bu durumu yönetmek için AI'ın önerdiği CancellationToken yapısını araştırdım.

İlk olarak aklıma doğrudan HttpClient üzerinden timeout vermek gelmişti. Ancak CancellationToken sayesinde hem zaman aşımını hem de kullanıcının isteği iptal etmesi durumunu yönetebileceğimi öğrendim.

Bu nedenle CancellationTokenSource kullanarak 4,5 saniyelik bir süre belirledim. Burada 5 saniye yerine 4,5 saniye tercih etmemizin sebebi hata mesajının hazırlanması ve sonuç ekranının kullanıcıya gösterilmesi için de zaman bırakmak.

### Controller tarafında nasıl ilerledim?

PoliceController içerisine Teklif adında yeni bir action oluşturuldu.

Kullanıcıdan poliçe numarası ve branş bilgisini doğrudan almak yerine yalnızca poliçenin ID değerini almayı tercih ettim. Çünkü kullanıcı tarayıcı üzerinden gönderilen parametreleri değiştirebilir.

ID üzerinden veritabanından ilgili poliçenin numarasını ve branşını aldım. Burada Görev 1'de performans konusunu da dikkate alarak Select ile sadece ihtiyacım olan alanları çektim.

Poliçe bulunamazsa NotFound() döndürdüm. Bulunması durumunda ise sigorta servisine istek göndererek gelen sonucu ViewModel aracılığıyla teklif ekranına aktardım.

### Teklif ekranını nasıl oluşturdum?

Mevcut projenin tasarımını koruyarak Bootstrap üzerinden sade bir teklif ekranı oluşturdum.

Başarılı bir teklif geldiğinde teklif numarası, sigorta şirketi, brüt prim ve geçerlilik tarihini ekranda gösterdim.

Brüt primin Türkiye'deki para formatına uygun gösterilmesi için tr-TR kültürünü kullandım.

Hata durumlarında ise kullanıcıya ilgili hata mesajını gösterip tekrar deneyebilmesi için bir buton ekledim.

## Yapay zekâyı nasıl kullandım?

Codex'ten projeyi 15 yılı aşkın deneyime sahip bir yazılımcı gözüyle incelemesini istedim. Kendi çözüm önerilerimi paylaştım, gözümden kaçan noktaları ve farklı yaklaşımları birlikte değerlendirdik.

Görev 2'de kodu adım adım Codex'e yazdırdım. Yazdığı kodu inceledim, alışık olmadığım tercihlerin nedenini sordum ve değişiklikleri ayrı commit'lerle kaydettim. Son testleri Codex'e yaptırdım, ardından kendim de manuel olarak test ettim. Bu notları düzenlerken de Codex'ten destek aldım.
