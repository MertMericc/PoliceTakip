using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoliceTakip.Data;
using PoliceTakip.Models;

namespace PoliceTakip.Controllers;

public class PoliceController : Controller
{
    private readonly AppDbContext _db;

    public PoliceController(AppDbContext db)
    {
        _db = db;
    }

    // Poliçe listesi: branş ve başlangıç tarihi aralığına göre filtrelenir
    public IActionResult Index(Brans? brans, DateTime? baslangic, DateTime? bitis)
    {
        var policeler = _db.Policeler.Include(p => p.Musteri).ToList();

        if (brans.HasValue)
            policeler = policeler.Where(p => p.Brans == brans.Value).ToList();

        if (baslangic.HasValue)
            policeler = policeler.Where(p => p.BaslangicTarihi >= baslangic.Value).ToList();

        if (bitis.HasValue)
        {
            var bitisSiniri = bitis.Value.Date.AddDays(1);
            policeler = policeler.Where(p => p.BaslangicTarihi < bitisSiniri).ToList();
        }

        var model = new PoliceListeViewModel
        {
            Brans = brans,
            Baslangic = baslangic,
            Bitis = bitis,
            Policeler = policeler.OrderByDescending(p => p.BaslangicTarihi).ToList()
        };

        return View(model);
    }

    public IActionResult Detay(int id)
    {
        var police = _db.Policeler
            .Include(p => p.Musteri)
            .FirstOrDefault(p => p.Id == id);

        if (police == null)
            return NotFound();

        return View(police);
    }
}
