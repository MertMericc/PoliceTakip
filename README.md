# Poliçe Takip – Teknik Case

Bu küçük proje, sigorta acentelerinin poliçelerini listelediği hayali bir uygulama.

## Kurulum

- .NET 8 SDK gerekli.
- Proje klasöründe `dotnet run` komutunu çalıştır ve tarayıcıda `http://localhost:5080` adresini aç.
- Veritabanı (SQLite) ilk çalıştırmada otomatik oluşur ve örnek verilerle dolar. Sıfırlamak istersen `policetakip.db` dosyasını silip uygulamayı yeniden başlatman yeterli.

## Görev 1 – Liste filtresindeki hata

Kullanıcılar şu şikâyeti iletti:

> "Başlangıç tarihi aralığına göre filtrelediğimde, 'en geç' olarak seçtiğim günde başlayan poliçeler listede çıkmıyor."

- Hatayı bul ve düzelt.
- Aynı action'da gözüne çarpan başka bir sorun varsa onu da düzelt.

## Görev 2 – Yenileme teklifi ekranı

Poliçe detay sayfasındaki **"Yenileme Teklifi Al"** butonu şu an çalışmıyor. Butona basıldığında:

1. Sigorta şirketinin teklif servisi çağrılsın (adres aşağıda).
2. Gelen teklif kullanıcıya bir sayfada gösterilsin: teklif no, şirket, brüt prim (TL formatında) ve geçerlilik tarihi.
3. Servis hata verdiğinde, teklif üretemediğini söylediğinde ya da çok geç cevap verdiğinde kullanıcı anlamlı bir mesaj görsün. Kullanıcı 5 saniyeden fazla beklememeli.

Teklifin veritabanına kaydedilmesine gerek yok.

### Teklif servisi

Servis proje içinde ama **başka bir firmanın servisiymiş gibi düşün; kodunu değiştirme** (`Controllers/MockSigortaController.cs`).

- Adres: `GET /mock-sigorta/teklif?policeNo=PLC-2026-0001&brans=Kasko`
- Servisin temel adresi `appsettings.json` içinde: `SigortaServisi:BaseUrl`
- Gerçek servisler gibi her zaman düzgün çalışmaz. Her durumu test edebilmen için senaryoyu zorlayabilirsin: `&senaryo=basarili`, `&senaryo=yavas`, `&senaryo=hata` veya `&senaryo=red`

Başarılı cevap örneği:

```xml
<TeklifCevap>
  <Basarili>true</Basarili>
  <TeklifNo>TK-261218-4821</TeklifNo>
  <PoliceNo>PLC-2026-0001</PoliceNo>
  <Brans>Kasko</Brans>
  <Sirket>Örnek Sigorta A.Ş.</Sirket>
  <BrutPrim>12500.50</BrutPrim>
  <GecerlilikTarihi>2027-01-02</GecerlilikTarihi>
</TeklifCevap>
```

Teklif üretilemediğinde örnek cevap:

```xml
<TeklifCevap>
  <Basarili>false</Basarili>
  <HataKodu>E-104</HataKodu>
  <HataMesaji>Poliçe için teklif üretilemedi: risk bilgileri eksik.</HataMesaji>
</TeklifCevap>
```

## Kurallar

- Yapay zekâ araçlarını kullanabilirsin. Nerede ve nasıl kullandığını aşağıdaki notta belirtmen yeterli.
- Mevcut yapıyı baştan değiştirmene gerek yok; projeye uygun, sade bir çözüm bekliyoruz.
- Proje klasörüne kısa bir `NOTLAR.md` ekle:
  - Görev 1'de sorunun nedeni neydi, nasıl düzelttin?
  - Görev 2'de hangi durumları nasıl ele aldın?
  - Yapay zekâyı nerede kullandın?
  - Daha fazla vaktin olsaydı neyi farklı yapardın?

## Teslim

- Projeyi zip olarak (`bin` ve `obj` klasörleri olmadan) ya da GitHub repo linki olarak gönder. Git kullanırsan commit geçmişini de görmek isteriz.
- Görüşmede yaklaşık 20–30 dakika kodunu anlatmanı isteyeceğiz.
