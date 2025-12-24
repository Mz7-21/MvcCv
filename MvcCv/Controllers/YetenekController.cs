using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MvcCv.Models.Entity;
using MvcCv.Repositories;

namespace MvcCv.Controllers
{
    public class YetenekController : Controller
    {
        // GET: Yetenek

        
        GenericRepository<TblYetenekler> repo = new GenericRepository<TblYetenekler>();
        public ActionResult Index()
        {
            var yeteneklers = repo.List();
            return View(yeteneklers);
        }
        [HttpGet]
        public ActionResult YetenekEkle()
        {
            
            return View();
        }
        [HttpPost]
        public ActionResult YetenekEkle(TblYetenekler p)
        {
            repo.TAdd(p);
            
            return RedirectToAction("Index");
        }
        public ActionResult YetenekSil(int id)
        {
            var yetenek = repo.Find(x => x.Id == id);
            repo.TDelete(yetenek);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult YetenekGuncelle(int id)
        {
            var yetenek = repo.Find(x => x.Id == id);
            return View(yetenek);
        }
        [HttpPost]
        public ActionResult YetenekGuncelle(TblYetenekler p)
        {
            var yetenek = repo.Find(x => x.Id == p.Id);
            yetenek.Yetenek = p.Yetenek;
            yetenek.oran = p.oran;
            repo.TUpdate(yetenek);
            return RedirectToAction("Index");
        }
    }
}