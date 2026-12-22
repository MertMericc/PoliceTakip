using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace PoliceTakip.Controllers;

/// <summary>
/// Dış bir sigorta şirketinin teklif servisini taklit eder.
/// Bu servisi başka bir firmaya aitmiş gibi düşünün: KODUNU DEĞİŞTİRMEYİN.
///
/// Adres: GET /mock-sigorta/teklif?policeNo=PLC-2026-0001&amp;brans=Kasko
///
/// Gerçek servisler gibi her zaman düzgün çalışmaz:
///  - bazen çok yavaş cevap verir,
///  - bazen HTTP 500 döner,
///  - bazen HTTP 200 döner ama teklif üretemediğini söyler.
///
/// Test için senaryoyu zorlayabilirsiniz: &amp;senaryo=basarili | yavas | hata | red
/// </summary>
[Route("mock-sigorta")]
public class MockSigortaController : Controller
{
    [HttpGet("teklif")]
    public async Task<IActionResult> Teklif(string policeNo, string brans, string? senaryo = null)
    {
        senaryo ??= RastgeleSenaryo();

        if (senaryo == "yavas")
            await Task.Delay(TimeSpan.FromSeconds(8));
        else
            await Task.Delay(Random.Shared.Next(200, 800));

        if (senaryo == "hata")
            return StatusCode(500, "Internal Server Error");

        string xml;

        if (senaryo == "red")
        {
            xml = """
                  <?xml version="1.0" encoding="utf-8"?>
                  <TeklifCevap>
                    <Basarili>false</Basarili>
                    <HataKodu>E-104</HataKodu>
                    <HataMesaji>Poliçe için teklif üretilemedi: risk bilgileri eksik.</HataMesaji>
                  </TeklifCevap>
                  """;
        }
        else
        {
            var prim = Math.Round((decimal)(Random.Shared.NextDouble() * 15000 + 2000), 2);
            var teklifNo = $"TK-{DateTime.Now:yyMMdd}-{Random.Shared.Next(1000, 9999)}";
            var gecerlilik = DateTime.Today.AddDays(15).ToString("yyyy-MM-dd");

            xml = $"""
                   <?xml version="1.0" encoding="utf-8"?>
                   <TeklifCevap>
                     <Basarili>true</Basarili>
                     <TeklifNo>{teklifNo}</TeklifNo>
                     <PoliceNo>{policeNo}</PoliceNo>
                     <Brans>{brans}</Brans>
                     <Sirket>Örnek Sigorta A.Ş.</Sirket>
                     <BrutPrim>{prim.ToString("0.00", CultureInfo.InvariantCulture)}</BrutPrim>
                     <GecerlilikTarihi>{gecerlilik}</GecerlilikTarihi>
                   </TeklifCevap>
                   """;
        }

        return Content(xml, "application/xml", Encoding.UTF8);
    }

    private static string RastgeleSenaryo()
    {
        var zar = Random.Shared.Next(100);
        return zar switch
        {
            < 55 => "basarili",
            < 70 => "yavas",
            < 85 => "hata",
            _ => "red"
        };
    }
}
