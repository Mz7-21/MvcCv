using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MvcCv.Models.Entity;

namespace MvcCv.Controllers
{
    [AllowAnonymous]
    public class DefaultController : Controller
    {
        // GET: Default

         DbCvEntities db = new DbCvEntities();

        public ActionResult Index()
        {
            var degerler = db.TblHakkinda.ToList();
            return View(degerler);
        }
        public PartialViewResult SosyalMedya()
        {
            var sosyal = db.TblSosyalMedya.Where(x=>x.Durum==true).ToList();
            return PartialView(sosyal);
        }
        public PartialViewResult Deneyim()
        {
            var deneyim = db.TblDeneyimler.ToList();
            return PartialView(deneyim);
        }
        public PartialViewResult Egitim()
        {
            var egitim = db.TblEgitimler.ToList();
            return PartialView(egitim);
        }
        public PartialViewResult Yetenekler()
        {
            var yetenekler = db.TblYetenekler.ToList();
            return PartialView(yetenekler);
        }
        public PartialViewResult Hobiler()
        {
            var hobiler = db.TblHobiler.ToList();
            return PartialView(hobiler);
        }
        public PartialViewResult Sertifikalar()
        {
            var sertifikalar = db.TblSertifikalar.ToList();
            return PartialView(sertifikalar);
        }
        [HttpGet]
        public PartialViewResult Iletisim()
        {

            return PartialView();
        }
        [HttpPost]
        public PartialViewResult Iletisim(TblIletisim t)
        {
            t.Tarih = DateTime.Parse(DateTime.Now.ToShortDateString());// sadece tarihi alır saati almaz başka yöntem datetime.now.toshortdatestring
            db.TblIletisim.Add(t);
            db.SaveChanges();
            return PartialView();
        }
    }
}