using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.Pkcs;
using WebUygulamaProje1.Models;
using WebUygulamaProje1.Utility;

namespace WebUygulamaProje1.Controllers
{
    public class KitapTuruController : Controller
    {
        private readonly IKitapTuruRepository _kitapTuruRepository;

        public KitapTuruController(IKitapTuruRepository context)
        {
            _kitapTuruRepository = context;
        }
        public IActionResult Index()
        {
            List<KitapTuru> objKitapTuruList = _kitapTuruRepository.GetAll().ToList();
            return View(objKitapTuruList);
        }

        public IActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(KitapTuru kitapTuru)
        {

          if (ModelState.IsValid)
            {
                _kitapTuruRepository.Ekle(kitapTuru);
                _kitapTuruRepository.Kaydet();//savechanges() yapmazsanız bilgileriniz veri tabanına eklenmez.
                TempData["basarili"] = "Yeni Kitap Türü başarıyla oluşturuldu!";
                return RedirectToAction("Index", "KitapTuru");
            }
            return View();

        }
        public IActionResult Guncelle(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            KitapTuru? kitapTuruVt = _kitapTuruRepository.Get(u => u.Id == id); //Expression<Func<T, bool>> filtre
            if (kitapTuruVt == null)
            {
                return NotFound();
            }

            return View(kitapTuruVt);
        }

        [HttpPost]
        public IActionResult Guncelle(KitapTuru kitapTuru)
        {

            if (ModelState.IsValid)
            {
                _kitapTuruRepository.Guncelle(kitapTuru);
                _kitapTuruRepository.Kaydet();//savechanges() yapmazsanız bilgileriniz veri tabanına eklenmez.
                TempData["basarili"] = "Yeni Kitap Türü başarıyla güncellendi!";
                return RedirectToAction("Index", "KitapTuru");//Listeyi tekrar görüyoruz.
            }
            return View();

        }
        //GET ACTİON
        //Bu kısım Sil butonuna basıldığında gelen kısımdır.
        public IActionResult Sil(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            KitapTuru? kitapTuruVt = _kitapTuruRepository.Get(u => u.Id == id);
            if (kitapTuruVt == null)
            {
                return NotFound();
            }

            return View(kitapTuruVt);
        }
        [HttpPost, ActionName("Sil")]//Bu kısım Kitap Türü Sil butonuna basıldığında silen kısımdır.
        public IActionResult SilPOST(int? id)
        {
            KitapTuru? kitapTuru = _kitapTuruRepository.Get(u => u.Id == id);
            if (kitapTuru == null)
            {
                return NotFound();
            }
            _kitapTuruRepository.Sil(kitapTuru);
            _kitapTuruRepository.Kaydet();
            TempData["basarili"] = "Kayıt Silme işlemi başarılı!";
            return RedirectToAction("Index", "KitapTuru");
        }
    }
}