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
using Injaz.Ordering.Portal.Authorization;

namespace Injaz.Ordering.Portal.Controllers
{
    [Auth]
    public class ItemCategoriesController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: ItemCategories
        public ActionResult Index()
        {
            var itemCategories = db.ItemCategories.Include(i => i.AspNetUser).Include(i => i.AspNetUser1);
            return View(itemCategories.ToList());
        }

        // GET: ItemCategories/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ItemCategory itemCategory = db.ItemCategories.Find(id);
            if (itemCategory == null)
            {
                return HttpNotFound();
            }
            return View(itemCategory);
        }

        // GET: ItemCategories/Create
        public ActionResult Create()
        {
            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name");
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name");
            return View();
        }

        // POST: ItemCategories/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Code,Name,NameAr,CreatedBy,CreatedDate,LastModfied,ModifiedBy,Description,IsActive,IsTrackedBySerial")] ItemCategory itemCategory, HttpPostedFileBase file, HttpPostedFileBase fileAr)
        {
            if (ModelState.IsValid)
            {
                var categoryInDb = db.ItemCategories.FirstOrDefault(i => i.Id == itemCategory.Id);
                if (categoryInDb != null)
                {
                    ViewBag.msg = "Item Categorie id Already Exist";
                    return View(itemCategory);
                }
                if (file != null)
                {
                    string extension = System.IO.Path.GetExtension(file.FileName);
                    string newFileName = Guid.NewGuid() + extension;
                    string physicalPath = Server.MapPath("~/upload/" + newFileName);
                    file.SaveAs(physicalPath);
                    itemCategory.Icon = "http://85.195.107.2:8080/upload/" + newFileName;
                    itemCategory.Description = itemCategory.Icon;
                }
                if (fileAr != null)
                {
                    string extension = System.IO.Path.GetExtension(fileAr.FileName);
                    string newFileName = Guid.NewGuid() + extension;
                    string physicalPath = Server.MapPath("~/upload/" + newFileName);
                    fileAr.SaveAs(physicalPath);
                    itemCategory.IconAr = "http://85.195.107.2:8080/upload/" + newFileName;
                }
                
                itemCategory.CreatedBy = User.Identity.GetUserId();
                itemCategory.CreatedDate = DateTime.Now;
                db.ItemCategories.Add(itemCategory);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", itemCategory.CreatedBy);
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name", itemCategory.ModifiedBy);
            return View(itemCategory);
        }

        // GET: ItemCategories/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ItemCategory itemCategory = db.ItemCategories.Find(id);
            if (itemCategory == null)
            {
                return HttpNotFound();
            }
            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", itemCategory.CreatedBy);
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name", itemCategory.ModifiedBy);
            return View(itemCategory);
        }

        // POST: ItemCategories/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Code,Name,NameAr,CreatedBy,CreatedDate,LastModfied,ModifiedBy,Description,IsActive,IsTrackedBySerial")] ItemCategory itemCategory, HttpPostedFileBase file,  HttpPostedFileBase fileAr)
        {
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string extension = System.IO.Path.GetExtension(file.FileName);
                    string newFileName = Guid.NewGuid() + extension;
                    string physicalPath = Server.MapPath("~/upload/" + newFileName);
                    file.SaveAs(physicalPath);
                    itemCategory.Icon = "http://85.195.107.2:8080/upload/" + newFileName;
                }
                if (fileAr != null)
                {
                    string extension = System.IO.Path.GetExtension(fileAr.FileName);
                    string newFileName = Guid.NewGuid() + extension;
                    string physicalPath = Server.MapPath("~/upload/" + newFileName);
                    fileAr.SaveAs(physicalPath);
                    itemCategory.IconAr = "http://85.195.107.2:8080//upload/" + newFileName;
                }
                itemCategory.Description = itemCategory.Icon;
                itemCategory.ModifiedBy = User.Identity.GetUserId();
                itemCategory.LastModfied = DateTime.Now;
                db.Entry(itemCategory).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", itemCategory.CreatedBy);
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name", itemCategory.ModifiedBy);
            return View(itemCategory);
        }

        // GET: ItemCategories/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ItemCategory itemCategory = db.ItemCategories.Find(id);
            if (itemCategory == null)
            {
                return HttpNotFound();
            }
            return View(itemCategory);
        }

        // POST: ItemCategories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            ItemCategory itemCategory = db.ItemCategories.Find(id);
            db.ItemCategories.Remove(itemCategory);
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
