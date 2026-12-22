namespace PoliceTakip.Models;

public class Police
{
    public int Id { get; set; }
    public string PoliceNo { get; set; } = "";

    public int MusteriId { get; set; }
    public Musteri? Musteri { get; set; }

    public Brans Brans { get; set; }
    public decimal Prim { get; set; }

    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
}
