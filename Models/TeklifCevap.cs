using System.Xml.Serialization;

namespace PoliceTakip.Models;

public class TeklifCevap
{
    public bool? Basarili { get; set; }
    public string? TeklifNo { get; set; }
    public string? PoliceNo { get; set; }
    public string? Brans { get; set; }
    public string? Sirket { get; set; }
    public decimal? BrutPrim { get; set; }

    [XmlElement(DataType = "date")]
    public DateTime? GecerlilikTarihi { get; set; }

    public string? HataKodu { get; set; }
    public string? HataMesaji { get; set; }

    public static TeklifCevap Hata(string mesaj) => new() { Basarili = false, HataMesaji = mesaj };
}
