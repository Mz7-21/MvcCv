using MvcCv.Models.Entity;
using MvcCv.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcCv.Controllers
{
    public class HobiController : Controller
    {
        // GET: Hobi
        GenericRepository<TblHobiler> repo = new GenericRepository<TblHobiler>();
        
        public ActionResult Index()

        {
            var hobiler=repo.List();
            return View(hobiler);
        }
        [HttpGet]
        public ActionResult HobiGetir(int id)
        {
            var hobi = repo.Find(x => x.Id == id);
            return View(hobi);

        }
        [HttpPost]
        public ActionResult HobiGetir(TblHobiler p)
        {
            var hobi = repo.Find(x => x.Id == p.Id);
            hobi.Aciklama1 = p.Aciklama1;
            hobi.Aciklama2 = p.Aciklama2;
            
            repo.TUpdate(hobi);
            return RedirectToAction("Index");
        }


    }
}