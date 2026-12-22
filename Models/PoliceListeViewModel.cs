namespace PoliceTakip.Models;

public class PoliceListeViewModel
{
    public Brans? Brans { get; set; }
    public DateTime? Baslangic { get; set; }
    public DateTime? Bitis { get; set; }

    public List<Police> Policeler { get; set; } = new();
}
