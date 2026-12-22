using Microsoft.EntityFrameworkCore;
using PoliceTakip.Data;
using PoliceTakip.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddHttpClient<ISigortaService, SigortaService>(client =>
{
    var baseUrl = builder.Configuration["SigortaServisi:BaseUrl"]
        ?? throw new InvalidOperationException("Sigorta servisi adresi tanımlanmadı.");
    client.BaseAddress = new Uri(baseUrl, UriKind.Absolute);
    client.MaxResponseContentBufferSize = 64 * 1024;
});

var app = builder.Build();

// Veritabanını oluştur ve örnek verileri yükle
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    SeedData.Yukle(db);
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Police}/{action=Index}/{id?}");

app.Run();
