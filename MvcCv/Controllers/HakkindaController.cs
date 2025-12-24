using MvcCv.Models.Entity;
using MvcCv.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcCv.Controllers
{
    public class HakkindaController : Controller
    {
        // GET: Default1
        DbCvEntities db= new DbCvEntities();
        GenericRepository<TblHakkinda> repo = new GenericRepository<TblHakkinda>();
        [HttpGet]
        public ActionResult Index()

        {
            var hakkinda = repo.List();
            return View(hakkinda);
        }
        [HttpPost]

        public ActionResult Index(TblHakkinda p)

        {
            var t = repo.Find(x => x.Id == 1);
            t.Ad=p.Ad;
            t.Soyad=p.Soyad;
            t.Adres=p.Adres;
            t.Telefon=p.Telefon;
            t.Mail=p.Mail;
            t.Aciklama=p.Aciklama;
            t.Resim=p.Resim;
            
            repo.TUpdate(t);

            return RedirectToAction("Index");
        }

    }
}