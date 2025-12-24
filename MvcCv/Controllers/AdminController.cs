using MvcCv.Models.Entity;
using MvcCv.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace MvcCv.Controllers
{
   
    public class AdminController : Controller
    {
        // GET: Admin
        GenericRepository<TblAdmin> repo = new GenericRepository<TblAdmin>();
        public ActionResult Index()
        {
            var liste=repo.List();
            return View(liste);
        }
        [HttpGet]
        public ActionResult Ekle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Ekle(TblAdmin p)
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }

        public ActionResult Sil(int id)
        {
            var admin = repo.Find(x => x.Id == id);
            repo.TDelete(admin);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult Duzenle(int id)
        {
            var admin = repo.Find(x => x.Id == id);
            return View(admin);
        }
        [HttpPost]
        public ActionResult Duzenle(TblAdmin p)
        {
            var d = repo.Find(x => x.Id == p.Id);
            d.KullaniciAdi=p.KullaniciAdi;
            d.Sifre=p.Sifre;
            repo.TUpdate(d);
            return RedirectToAction("Index");
        }
    }
}