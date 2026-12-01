using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Injaz.Ordering.Context.DatabBases;
using System.Configuration;
using Microsoft.AspNet.Identity;
using Injaz.Ordering.Portal.Authorization;

namespace Injaz.Ordering.Portal.Controllers
{
    [Auth]
    public class BannersController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: Banners
        public ActionResult Index()
        {
            var banners = db.Banners.Include(b => b.AspNetUser).Include(b => b.AspNetUser1).Include(b => b.Brand);
             
            return View(banners.ToList());
        }
        public ActionResult PreviewImage(string image)
        {
            //string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();
            //var item = ItemManager.GetImageUrl(id);

            //string url = imageBaseUrl + item;

            return Redirect(image);
        }
        // GET: Banners/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Banner banner = db.Banners.Find(id);
            if (banner == null)
            {
                return HttpNotFound();
            }
            return PartialView(banner);
        }

        // GET: Banners/Create
        public ActionResult Create()
        {
            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name");
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name");
            ViewBag.BranId = new SelectList(db.Brands, "Id", "Name");
            ViewBag.CategoryId = new SelectList(db.ItemCategories, "Id", "Name");

            return PartialView();
        }

        // POST: Banners/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Name,NameAr,Image,Description,IsActive,BranId")] Banner banner, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                string extension = System.IO.Path.GetExtension(file.FileName);
                string newFileName = Guid.NewGuid() + extension;
                string physicalPath = Server.MapPath("~/upload/" + newFileName);
                // save image in folder
                file.SaveAs(physicalPath);

                banner.Image = "http://85.195.107.2:8080/upload/" + newFileName;
                banner.CreatedBy= User.Identity.GetUserId();
                banner.CreatedDate = DateTime.Now;
                db.Banners.Add(banner);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", banner.CreatedBy);
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name", banner.ModifiedBy);
            ViewBag.CategoryId = new SelectList(db.ItemCategories, "Id", "Name");
            ViewBag.BranId = new SelectList(db.Brands, "Id", "Name", banner.BranId);
            return View(banner);
        }

        // GET: Banners/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Banner banner = db.Banners.Find(id);
            if (banner == null)
            {
                return HttpNotFound();
            }
            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", banner.CreatedBy);
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name", banner.ModifiedBy);
            ViewBag.BranId = new SelectList(db.Brands, "Id", "Name", banner.BranId);
            ViewBag.CategoryId = new SelectList(db.ItemCategories, "Id", "Name",banner.CategoryId);
            return PartialView(banner);
        }

        // POST: Banners/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit( Banner banner, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
               
                if (file!=null)
                {
                    string extension = System.IO.Path.GetExtension(file.FileName);
                    string newFileName = Guid.NewGuid() + extension;
                    string physicalPath = Server.MapPath("~/upload/" + newFileName);
                    // save image in folder
                    file.SaveAs(physicalPath);
                    banner.Image = "http://85.195.107.2:8080/upload/" + newFileName;
                }
                //else
                //{
                //    banner.Image = db.Banners.FirstOrDefault(b=>b.Id== banner.Id).Image;

                //}

             
                banner.ModifiedBy= User.Identity.GetUserId();
                banner.LastModified = DateTime.Now;
                db.Entry(banner).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", banner.CreatedBy);
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name", banner.ModifiedBy);
            ViewBag.BranId = new SelectList(db.Brands, "Id", "Name", banner.BranId);
            ViewBag.CategoryId = new SelectList(db.ItemCategories, "Id", "Name",banner.CategoryId);
            return View(banner);
        }

        // GET: Banners/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Banner banner = db.Banners.Find(id);
            if (banner == null)
            {
                return HttpNotFound();
            }
            return PartialView(banner);
        }

        // POST: Banners/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Banner banner = db.Banners.Find(id);
            db.Banners.Remove(banner);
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
