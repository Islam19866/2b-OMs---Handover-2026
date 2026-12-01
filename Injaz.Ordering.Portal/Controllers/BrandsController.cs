using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Injaz.Ordering.Context.DatabBases;
using Microsoft.AspNet.Identity;
using System.Configuration;
using Injaz.Ordering.Portal.Authorization;

namespace Injaz.Ordering.Portal.Controllers
{
    [Auth]
    public class BrandsController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: Brands
        public ActionResult Index()
        {
            var brands = db.Brands;
            //string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();
            //foreach (var brand in brands)
            //{
            //    brand.Icon = imageBaseUrl + brand.Icon;
            //}

            return View(brands.ToList());
        }

        // GET: Brands/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Brand brand = db.Brands.Find(id);
            if (brand == null)
            {
                return HttpNotFound();
            }
            return View(brand);
        }

        // GET: Brands/Create
        public ActionResult Create()
        {
            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name");
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name");
            return View();
        }

        // POST: Brands/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Code,Name,NameAr,Icon,CreatedBy,CreatedDate,ModifiedBy,LastModified,Description,IsActive")] Brand brand, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string extension = System.IO.Path.GetExtension(file.FileName);
                    string newFileName = Guid.NewGuid() + extension;
                    string physicalPath = Server.MapPath("~/upload/" + newFileName);
                    file.SaveAs(physicalPath);
                    brand.Icon = "/upload/" + newFileName;
                }

                // save image in folder


            
                brand.CreatedBy = User.Identity.GetUserId();
                brand.CreatedDate = DateTime.Now;
                db.Brands.Add(brand);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", brand.CreatedBy);
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name", brand.ModifiedBy);
            return View(brand);
        }

        // GET: Brands/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Brand brand = db.Brands.Find(id);
            if (brand == null)
            {
                return HttpNotFound();
            }
            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", brand.CreatedBy);
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name", brand.ModifiedBy);
            return View(brand);
        }

        // POST: Brands/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Code,Name,NameAr,Icon,CreatedBy,CreatedDate,ModifiedBy,LastModified,Description,IsActive")] Brand brand, HttpPostedFileBase file)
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
                    brand.Icon = "/upload/" + newFileName;
                }

                db.Entry(brand).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", brand.CreatedBy);
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name", brand.ModifiedBy);
            return View(brand);
        }

        // GET: Brands/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Brand brand = db.Brands.Find(id);
            if (brand == null)
            {
                return HttpNotFound();
            }
            return View(brand);
        }

        // POST: Brands/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            Brand brand = db.Brands.Find(id);
            db.Brands.Remove(brand);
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
