using MvcCv.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;

namespace MvcCv.Repositories
{
    public class GenericRepository<T> where T : class,new () 
    {
        DbCvEntities db = new DbCvEntities();
        //listeleme
        public List<T> List()
        {
            return db.Set<T>().ToList();
        }
        //ekleme
        public void TAdd(T p)
        {
            db.Set<T>().Add(p);
            db.SaveChanges();
        }
        //silme
        public void TDelete(T p)
        {
            db.Set<T>().Remove(p);
            db.SaveChanges();
        }
        //Id'ye göre getir
        public T TGet(int id)
        {
            return db.Set<T>().Find(id);
        }
        //güncelleme
        public void TUpdate(T p)
        {
            db.SaveChanges();
        }
        public T Find(Expression<Func<T, bool>> where) 
        {
            return db.Set<T>().FirstOrDefault(where);
        }

    }
}