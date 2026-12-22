using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoliceTakip.Data;
using PoliceTakip.Models;
using PoliceTakip.Services;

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
        var query = _db.Policeler.AsNoTracking();

        if (brans.HasValue)
            query = query.Where(p => p.Brans == brans.Value);

        if (baslangic.HasValue)
            query = query.Where(p => p.BaslangicTarihi >= baslangic.Value);

        if (bitis.HasValue)
        {
            var bitisSiniri = bitis.Value.Date.AddDays(1);
            query = query.Where(p => p.BaslangicTarihi < bitisSiniri);
        }

        var model = new PoliceListeViewModel
        {
            Brans = brans,
            Baslangic = baslangic,
            Bitis = bitis,
            Policeler = query
                .Include(p => p.Musteri)
                .OrderByDescending(p => p.BaslangicTarihi)
                .ToList()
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

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Teklif(int id, string? senaryo,
        [FromServices] ISigortaService sigortaService, CancellationToken cancellationToken)
    {
        // Beş saniyelik sınır içinde sonuç sayfasını hazırlamak için de süre bırak.
        using var sureSiniri = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        sureSiniri.CancelAfter(TimeSpan.FromSeconds(4.5));

        var police = _db.Policeler
            .Where(p => p.Id == id)
            .Select(p => new { p.PoliceNo, p.Brans })
            .FirstOrDefault();

        if (police == null)
            return NotFound();

        TeklifCevap cevap;
        try
        {
            cevap = await sigortaService.TeklifAlAsync(
                police.PoliceNo, police.Brans.ToString(), senaryo, sureSiniri.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            cevap = TeklifCevap.Hata("Sigorta şirketi zamanında yanıt vermedi. Lütfen tekrar deneyin.");
        }

        return View(new TeklifViewModel(id, police.PoliceNo, cevap));
    }
}
