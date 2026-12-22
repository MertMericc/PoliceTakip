namespace PoliceTakip.Models;

public class Musteri
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string Sehir { get; set; } = "";

    public List<Police> Policeler { get; set; } = new();
}
