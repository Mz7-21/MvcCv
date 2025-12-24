using MvcCv.Models.Entity;
using MvcCv.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcCv.Controllers
{
    public class DeneyimController : Controller
    {
        // GET: Deneyim
        DeneyimRepository repo = new DeneyimRepository();
        public ActionResult Index()
        {
            var deneyim = repo.List();
            return View(deneyim);
        }
        [HttpGet]
        public ActionResult DeneyimEkle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DeneyimEkle(TblDeneyimler p)
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }

        public ActionResult DeneyimSil(int id)
        {
            var deneyim = repo.Find(x => x.Id == id);
            repo.TDelete(deneyim);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult DeneyimGetir(int id)
        {
            var deneyim = repo.Find(x => x.Id == id);
            return View(deneyim);
        }
        [HttpPost]
        public ActionResult DeneyimGetir(TblDeneyimler p)
        {
            var deneyim = repo.Find(x => x.Id == p.Id);
            deneyim.Baslik = p.Baslik;
            deneyim.AltBaslik = p.AltBaslik;
            deneyim.Aciklama = p.Aciklama;
            deneyim.Tarih = p.Tarih;
            repo.TUpdate(deneyim);
            return RedirectToAction("Index");
        }

    }
}