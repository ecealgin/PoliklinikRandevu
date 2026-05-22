using HR.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Linq;
using System.Web.Mvc;

namespace HR.Controllers
{
    [Authorize]
    public class RandevuController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {
            var doktorlar = db.Doktorlar.Where(d => !d.IsDeleted).ToList();
            return View(doktorlar);
        }

        public ActionResult RandevuAl(int doktorId, DateTime tarih)
        {
            var doktor = db.Doktorlar.Find(doktorId);
            var gunDegeri = tarih.DayOfWeek;
            var gun = db.CalismaGunleri.ToList()
                .FirstOrDefault(c => c.DoktorId == doktorId && c.Gun == gunDegeri);

            if (gun == null)
            {
                ViewBag.Hata = "Bu doktor seçilen gün çalışmıyor.";
                ViewBag.DoktorAd = doktor.Ad + " " + doktor.Soyad;
                return View();
            }

            var saatler = new System.Collections.Generic.List<TimeSpan>();
            var saat = gun.BaslangicSaat;
            while (saat < gun.BitisSaat)
            {
                saatler.Add(saat);
                saat = saat.Add(TimeSpan.FromMinutes(gun.RandevuSuresi));
            }

            var doluSaatler = db.Randevular
                .Where(r => r.DoktorId == doktorId &&
                       r.RandevuTarihi == tarih.Date &&
                       r.Durum == "Aktif" &&
                       !r.IsDeleted)
                .ToList()
                .Select(r => r.Saat)
                .ToList();

            var bosSaatler = saatler.Where(s => !doluSaatler.Contains(s)).ToList();

            ViewBag.DoktorId = doktorId;
            ViewBag.DoktorAd = doktor.Ad + " " + doktor.Soyad;
            ViewBag.Tarih = tarih;
            ViewBag.BosSaatler = bosSaatler;

            return View();
        }

        [HttpPost]
        public ActionResult RandevuKaydet(int doktorId, string tarih, string saat, string notlar)
        {
            var userId = User.Identity.GetUserId();
            var tarihDt = DateTime.ParseExact(tarih, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            var saatTs = TimeSpan.Parse(saat);

            var mevcutRandevu = db.Randevular
                .Where(r => r.DoktorId == doktorId &&
                       r.RandevuTarihi == tarihDt.Date &&
                       r.Durum == "Aktif" &&
                       !r.IsDeleted)
                .ToList()
                .FirstOrDefault(r => r.Saat == saatTs);

            if (mevcutRandevu != null)
            {
                TempData["Hata"] = "Bu saat dolu, lütfen başka bir saat seçin!";
                return RedirectToAction("RandevuAl", new { doktorId, tarih });
            }

            var randevu = new Randevu
            {
                DoktorId = doktorId,
                UserId = userId,
                RandevuTarihi = tarihDt.Date,
                Saat = saatTs,
                Durum = "Aktif",
                Notlar = notlar,
                IsDeleted = false
            };

            db.Randevular.Add(randevu);
            db.SaveChanges();

            return RedirectToAction("Randevularim");
        }
        public ActionResult Randevularim()
        {
            var userId = User.Identity.GetUserId();
            var randevular = db.Randevular
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.RandevuTarihi)
                .ToList();
            return View(randevular);
        }
        public ActionResult Guncelle(int id)
        {
            var userId = User.Identity.GetUserId();
            var randevu = db.Randevular.FirstOrDefault(r => r.RandevuId == id && r.UserId == userId);
            if (randevu == null) return HttpNotFound();

            var doktor = db.Doktorlar.Find(randevu.DoktorId);
            ViewBag.DoktorAd = doktor.Ad + " " + doktor.Soyad;
            ViewBag.DoktorId = randevu.DoktorId;
            ViewBag.MevcutTarih = randevu.RandevuTarihi.ToString("yyyy-MM-dd");
            ViewBag.MevcutSaat = randevu.Saat.ToString(@"hh\:mm");
            ViewBag.Notlar = randevu.Notlar;

            return View(randevu);
        }

        [HttpPost]
        public ActionResult Guncelle(int id, string tarih, string saat, string notlar)
        {
            var userId = User.Identity.GetUserId();
            var randevu = db.Randevular.FirstOrDefault(r => r.RandevuId == id && r.UserId == userId);
            if (randevu == null) return HttpNotFound();

            var tarihDt = DateTime.ParseExact(tarih, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            var saatTs = TimeSpan.Parse(saat);

            var mevcutRandevu = db.Randevular
                .Where(r => r.DoktorId == randevu.DoktorId &&
                       r.RandevuTarihi == tarihDt.Date &&
                       r.Durum == "Aktif" &&
                       !r.IsDeleted &&
                       r.RandevuId != id)
                .ToList()
                .FirstOrDefault(r => r.Saat == saatTs);

            if (mevcutRandevu != null)
            {
                TempData["Hata"] = "Bu saat dolu, lütfen başka bir saat seçin!";
                return RedirectToAction("Guncelle", new { id });
            }

            randevu.RandevuTarihi = tarihDt.Date;
            randevu.Saat = saatTs;
            randevu.Notlar = notlar;
            db.SaveChanges();

            return RedirectToAction("Randevularim");
        }

        public ActionResult Iptal(int id)
        {
            var userId = User.Identity.GetUserId();
            var randevu = db.Randevular.FirstOrDefault(r => r.RandevuId == id && r.UserId == userId);
            if (randevu == null) return HttpNotFound();
            return View(randevu);
        }

        [HttpPost]
        public ActionResult Iptal(int id, string iptalNedeni)
        {
            var userId = User.Identity.GetUserId();
            var randevu = db.Randevular.FirstOrDefault(r => r.RandevuId == id && r.UserId == userId);
            if (randevu != null)
            {
                randevu.Durum = "İptal";
                randevu.IptalNedeni = iptalNedeni;
                randevu.IsDeleted = true;
                db.SaveChanges();
            }
            return RedirectToAction("Randevularim");
        }
    }
}