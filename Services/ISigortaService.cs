using PoliceTakip.Models;

namespace PoliceTakip.Services;

public interface ISigortaService
{
    Task<TeklifCevap> TeklifAlAsync(
        string policeNo, string brans, string? senaryo, CancellationToken cancellationToken);
}
