using System.Xml;
using System.Xml.Serialization;
using Microsoft.AspNetCore.WebUtilities;
using PoliceTakip.Models;

namespace PoliceTakip.Services;

public class SigortaService : ISigortaService
{
    private static readonly XmlSerializer Serializer = new(typeof(TeklifCevap));
    private const string GecersizYanit = "Sigorta şirketinden geçerli bir teklif yanıtı alınamadı.";

    private readonly HttpClient _httpClient;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<SigortaService> _logger;

    public SigortaService(HttpClient httpClient, IWebHostEnvironment environment, ILogger<SigortaService> logger)
    {
        _httpClient = httpClient;
        _environment = environment;
        _logger = logger;
    }

    public async Task<TeklifCevap> TeklifAlAsync(
        string policeNo, string brans, string? senaryo, CancellationToken cancellationToken)
    {
        var parametreler = new Dictionary<string, string?>
        {
            ["policeNo"] = policeNo,
            ["brans"] = brans
        };

        if (_environment.IsDevelopment() && senaryo is "basarili" or "red" or "hata" or "yavas")
            parametreler["senaryo"] = senaryo;

        var adres = QueryHelpers.AddQueryString("mock-sigorta/teklif", parametreler);
        try
        {
            using var response = await _httpClient.GetAsync(adres, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Teklif servisi HTTP {StatusCode} döndürdü.", (int)response.StatusCode);
                return TeklifCevap.Hata("Sigorta servisinde bir hata oluştu. Lütfen daha sonra tekrar deneyin.");
            }

            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            return YanitOku(stream, policeNo, brans);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Teklif servisine bağlanılamadı.");
            return TeklifCevap.Hata("Sigorta servisine ulaşılamadı. Lütfen daha sonra tekrar deneyin.");
        }
    }

    private TeklifCevap YanitOku(Stream stream, string policeNo, string brans)
    {
        TeklifCevap? cevap;
        try
        {
            using var reader = XmlReader.Create(stream);
            cevap = (TeklifCevap?)Serializer.Deserialize(reader);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Teklif servisinin XML yanıtı okunamadı.");
            return TeklifCevap.Hata(GecersizYanit);
        }

        // HTTP 200 ile gelen bir yanıt da teklif reddi olabilir.
        if (cevap?.Basarili == false)
        {
            if (string.IsNullOrWhiteSpace(cevap.HataMesaji))
                cevap.HataMesaji = "Sigorta şirketi bu poliçe için teklif oluşturamadı.";

            return cevap;
        }

        if (cevap?.Basarili != true || cevap.PoliceNo != policeNo || cevap.Brans != brans ||
            string.IsNullOrWhiteSpace(cevap.TeklifNo) || string.IsNullOrWhiteSpace(cevap.Sirket) ||
            cevap.BrutPrim is null or < 0 || cevap.GecerlilikTarihi is null)
        {
            _logger.LogWarning("Teklif yanıtı eksik veya istenen poliçeyle eşleşmiyor.");
            return TeklifCevap.Hata(GecersizYanit);
        }

        return cevap;
    }
}
