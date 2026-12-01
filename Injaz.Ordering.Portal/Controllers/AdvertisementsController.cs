using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Injaz.Ordering.Context.DatabBases;
using Injaz.Ordering.Portal.Authorization;

namespace Injaz.Ordering.Portal.Controllers
{
    public class AdvertisementsController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        [Auth]
        // GET: Advertisements
        public ActionResult Index()
        {
            var advertisements = db.Advertisements.Include(a => a.Item);
             
            return View(advertisements.ToList());
        }

        // GET: Advertisements/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Advertisement advertisement = db.Advertisements.Find(id);
            if (advertisement == null)
            {
                return HttpNotFound();
            }
            return View(advertisement);
        }

        
        // GET: Advertisements/Create
        public ActionResult Create()
        {
  //          ViewBag.ItemCode = new SelectList(db.Items, "Code", "Name");
            return View();
        }

        // POST: Advertisements/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Title,Text,ImageUrl,IsActive,ClosedDate,ItemCode")] Advertisement advertisement, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string extension = System.IO.Path.GetExtension(file.FileName);
                    string newFileName = Guid.NewGuid() + extension;
                    string physicalPath = Server.MapPath("~/upload/" + newFileName);
                    // save image in folder
                    file.SaveAs(physicalPath);

                    advertisement.ImageUrl = "http://85.195.107.2:8080/upload/" + newFileName;
                }
                db.Advertisements.Add(advertisement);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

//ViewBag.ItemCode = new SelectList(db.Items, "Code", "Name", advertisement.ItemCode);
            return View(advertisement);
        }

        // GET: Advertisements/Edit/
         
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Advertisement advertisement = db.Advertisements.Find(id);
            if (advertisement == null)
            {
                return HttpNotFound();
            }
    //        ViewBag.ItemCode = new SelectList(db.Items, "Code", "Name", advertisement.ItemCode);
            return View(advertisement);
        }

        // POST: Advertisements/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Title,Text,ImageUrl,IsActive,ClosedDate,ItemCode")] Advertisement advertisement, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string extension = System.IO.Path.GetExtension(file.FileName);
                    string newFileName = Guid.NewGuid() + extension;
                    string physicalPath = Server.MapPath("~/upload/" + newFileName);
                    // save image in folder
                    file.SaveAs(physicalPath);
                    advertisement.ImageUrl = "http://85.195.107.2:8080/upload/" + newFileName;
                }

                db.Entry(advertisement).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
      //      ViewBag.ItemCode = new SelectList(db.Items, "Code", "Name", advertisement.ItemCode);
            return View(advertisement);
        }

        // GET: Advertisements/Delete/
         
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Advertisement advertisement = db.Advertisements.Find(id);
            if (advertisement == null)
            {
                return HttpNotFound();
            }
            return View(advertisement);
        }

        // POST: Advertisements/Delete/5
         
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Advertisement advertisement = db.Advertisements.Find(id);
            db.Advertisements.Remove(advertisement);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
