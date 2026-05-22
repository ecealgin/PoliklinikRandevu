using HR.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace HR.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {
            var doktorlar = db.Doktorlar.Where(d => !d.IsDeleted).ToList();
            ViewBag.Pozisyonlar = db.Pozisyonlar.Where(p => !p.IsDeleted).ToList();
            return View(doktorlar);
        }
        public ActionResult DoktorEkle()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DoktorEkle(Doktor doktor)
        {
            if (ModelState.IsValid)
            {
                doktor.IsDeleted = false;
                db.Doktorlar.Add(doktor);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(doktor);
        }

        public ActionResult DoktorDüzenle(int id)
        {
            var doktor = db.Doktorlar.Find(id);
            if (doktor == null) return HttpNotFound();
            return View(doktor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DoktorDüzenle(Doktor doktor)
        {
            if (ModelState.IsValid)
            {
                db.Entry(doktor).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(doktor);
        }

        public ActionResult DoktorSil(int id)
        {
            var doktor = db.Doktorlar.Find(id);
            if (doktor != null)
            {
                doktor.IsDeleted = true;
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public ActionResult CalismaGunleri(int doktorId)
        {
            var doktor = db.Doktorlar.Find(doktorId);
            if (doktor == null) return HttpNotFound();
            ViewBag.DoktorAd = doktor.Ad + " " + doktor.Soyad;
            ViewBag.DoktorId = doktorId;
            var gunler = db.CalismaGunleri.Where(c => c.DoktorId == doktorId).ToList();
            return View(gunler);
        }

        public ActionResult CalismaGunuEkle(int doktorId)
        {
            ViewBag.DoktorId = doktorId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CalismaGunuEkle(int DoktorId, System.DayOfWeek Gun, string BaslangicSaat, string BitisSaat)
        {
            var gun = new CalismaGunu
            {
                DoktorId = DoktorId,
                Gun = Gun,
                BaslangicSaat = System.TimeSpan.Parse(BaslangicSaat),
                BitisSaat = System.TimeSpan.Parse(BitisSaat),
                RandevuSuresi = 20
            };
            db.CalismaGunleri.Add(gun);
            db.SaveChanges();
            return RedirectToAction("CalismaGunleri", new { doktorId = DoktorId });
        }

        public ActionResult CalismaGunuSil(int id)
        {
            var gun = db.CalismaGunleri.Find(id);
            if (gun != null)
            {
                int doktorId = gun.DoktorId;
                db.CalismaGunleri.Remove(gun);
                db.SaveChanges();
                return RedirectToAction("CalismaGunleri", new { doktorId = doktorId });
            }
            return RedirectToAction("Index");
        }

        public ActionResult Randevular()
        {
            var randevular = db.Randevular
                .Include("Doktor")
                .Include("Kullanici")
                .OrderByDescending(r => r.RandevuTarihi)
                .ToList();
            return View(randevular);
        }

        public ActionResult RandevuIptal(int id)
        {
            var randevu = db.Randevular.Find(id);
            if (randevu == null) return HttpNotFound();
            return View(randevu);
        }

        [HttpPost]
        public ActionResult RandevuIptal(int id, string iptalNedeni)
        {
            var randevu = db.Randevular.Find(id);
            if (randevu != null)
            {
                randevu.Durum = "İptal";
                randevu.IptalNedeni = iptalNedeni;
                randevu.IsDeleted = true;
                db.SaveChanges();
            }
            return RedirectToAction("Randevular");
        }

        public ActionResult Kullanicilar()
        {
            var kullanicilar = db.Users.ToList();
            return View(kullanicilar);
        }

        public ActionResult RolDegistir(string userId, string rol)
        {
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));
            var mevcutRoller = userManager.GetRoles(userId);
            userManager.RemoveFromRoles(userId, mevcutRoller.ToArray());
            userManager.AddToRole(userId, rol);
            return RedirectToAction("Kullanicilar");
        }

        public ActionResult KullaniciSil(string userId)
        {
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));
            var user = userManager.FindById(userId);
            if (user != null)
                userManager.Delete(user);
            return RedirectToAction("Kullanicilar");
        }

        public ActionResult Pozisyonlar()
        {
            var pozisyonlar = db.Pozisyonlar.Where(p => !p.IsDeleted).ToList();
            return View(pozisyonlar);
        }

        [HttpPost]
        public ActionResult PozisyonEkle(string ad)
        {
            db.Pozisyonlar.Add(new Pozisyon { Ad = ad, IsDeleted = false });
            db.SaveChanges();
            return RedirectToAction("Pozisyonlar");
        }

        public ActionResult PozisyonSil(int id)
        {
            var pozisyon = db.Pozisyonlar.Find(id);
            if (pozisyon != null)
            {
                pozisyon.IsDeleted = true;
                db.SaveChanges();
            }
            return RedirectToAction("Pozisyonlar");
        }
    }
}