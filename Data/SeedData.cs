using PoliceTakip.Models;

namespace PoliceTakip.Data;

public static class SeedData
{
    public static void Yukle(AppDbContext db)
    {
        if (db.Musteriler.Any())
            return;

        // Tüm isimler hayalidir.
        var adlar = new[]
        {
            "Ayşe Demirtaş", "Mehmet Kaya", "Zeynep Arslan", "Can Öztürk", "Elif Şahin",
            "Burak Yıldız", "Selin Aydın", "Emre Koç", "Deniz Çelik", "Gizem Polat",
            "Oğuz Erdem", "Nazlı Kurt", "Kerem Aksoy", "Ece Taş", "Murat Güler"
        };
        var sehirler = new[] { "İstanbul", "Ankara", "İzmir", "Bursa", "Kocaeli" };

        var musteriler = adlar
            .Select((ad, i) => new Musteri { AdSoyad = ad, Sehir = sehirler[i % sehirler.Length] })
            .ToList();

        db.Musteriler.AddRange(musteriler);
        db.SaveChanges();

        var rnd = new Random(42);
        var branslar = Enum.GetValues<Brans>();
        var ilkGun = new DateTime(2026, 11, 1);

        for (var i = 1; i <= 60; i++)
        {
            var baslangic = ilkGun
                .AddDays(rnd.Next(0, 45))
                .AddHours(rnd.Next(9, 18))
                .AddMinutes(rnd.Next(0, 60));

            db.Policeler.Add(new Police
            {
                PoliceNo = $"PLC-2026-{i:D4}",
                MusteriId = musteriler[rnd.Next(musteriler.Count)].Id,
                Brans = branslar[rnd.Next(branslar.Length)],
                Prim = Math.Round((decimal)(rnd.NextDouble() * 20000 + 1500), 2),
                BaslangicTarihi = baslangic,
                BitisTarihi = baslangic.AddYears(1)
            });
        }

        db.SaveChanges();
    }
}
