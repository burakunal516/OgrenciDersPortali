using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersPortali.Data;
using OgrenciDersPortali.Models;

namespace OgrenciDersPortali.Controllers
{
    public class OgrenciController : Controller
    {
        private readonly OkulDbContext _db;

        // OkulDbContext'i Controller'a alıyoruz
        public OgrenciController(OkulDbContext db)
        {
            _db = db;
        }

        // 1) Veritabanındaki öğrencileri çekip listeler (/Ogrenci veya /Ogrenci/Index)
        public async Task<IActionResult> Index()
        {
            var ogrenciler = await _db.Ogrenciler.ToListAsync();
            return View(ogrenciler);
        }

        // 2) Yeni öğrenci ekleme formunu açar (/Ogrenci/Ekle)
        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        // 3) Formdan gelen öğrenciyi SQL veritabanına kaydeder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(Ogrenci yeniOgrenci)
        {
            if (ModelState.IsValid)
            {
                _db.Ogrenciler.Add(yeniOgrenci);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(yeniOgrenci);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var ogrenci = await _db.Ogrenciler.FindAsync(id);
            if (ogrenci != null)
            {
                _db.Ogrenciler.Remove(ogrenci);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}