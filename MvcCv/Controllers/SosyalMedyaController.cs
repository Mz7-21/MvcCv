using MvcCv.Models.Entity;
using MvcCv.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcCv.Controllers
{
    public class SosyalMedyaController : Controller
    {
        // GET: SosyalMedya
        GenericRepository<TblSosyalMedya> repo = new GenericRepository<TblSosyalMedya>();
        public ActionResult Index()
        {
            var veriler = repo.List();
            return View(veriler);
        }
        [HttpGet]
        public ActionResult SosyalMedyaEkle()
        {
            
            return View();
        }
        [HttpPost]
        public ActionResult SosyalMedyaEkle(TblSosyalMedya p) 
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult SosyalMedyaGuncelle(int id) 
        {
            var hesap=repo.Find(x=>x.Id==id);
            return View();
        }
        [HttpPost]
        public ActionResult SosyalMedyaGuncelle(TblSosyalMedya p)
        {
            var hesap = repo.Find(x => x.Id ==p.Id);
            hesap.Ad=p.Ad;
            hesap.Durum=true;
            hesap.Link=p.Link;
            hesap.ikon=p.ikon;
            repo.TUpdate(hesap);
            return RedirectToAction("Index");
        }
        public ActionResult Sil(int id) 
        {
            var hesap =repo.Find(x=>x.Id==id);
            hesap.Durum = false;
            repo.TUpdate(hesap);
            return RedirectToAction("Index");

        }
    }
}