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
    public class PartnersController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: Partners
        public ActionResult Index()
        {
            return View(db.Partners.ToList());
        }

        // GET: Partners/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Partner partner = db.Partners.Find(id);
            if (partner == null)
            {
                return HttpNotFound();
            }
            return PartialView(partner);
        }

        // GET: Partners/Create
        public ActionResult Create()
        {
            ViewBag.InventWarehouseId = new SelectList(db.Warehouses, "Code", "Name");
            return PartialView();
        }

        // POST: Partners/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Code,Name,NameAr,InventSiteId,InventWarehouseId,Address,Phone,PersonalContact")] Partner partner)
        {
            if (ModelState.IsValid)
            {
                partner.CreateBy = User.Identity.GetUserId();
                partner.CreatedDate = DateTime.Now;
                db.Partners.Add(partner);
                db.SaveChanges();

                return RedirectToAction("Index");
            }
            ViewBag.InventWarehouseId = new SelectList(db.Warehouses, "Code", "Name", partner.InventWarehouseId);
            return View(partner);
        }

        // GET: Partners/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Partner partner = db.Partners.Find(id);
            if (partner == null)
            {
                return HttpNotFound();
            }
            ViewBag.InventWarehouseId = new SelectList(db.Warehouses, "Code", "Name", partner.InventWarehouseId);
            return PartialView(partner);
        }

        // POST: Partners/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Code,Name,NameAr,InventSiteId,InventWarehouseId,Address,Phone,PersonalContact,CreateBy,CreatedDate")] Partner partner)
        {
            if (ModelState.IsValid)
            {
                partner.ModifiedBy = User.Identity.GetUserId();
                partner.LastModified = DateTime.Now;
                db.Entry(partner).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.InventWarehouseId = new SelectList(db.Warehouses, "Code", "Name", partner.InventWarehouseId);
            return PartialView(partner);
        }

        // GET: Partners/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Partner partner = db.Partners.Find(id);
            if (partner == null)
            {
                return HttpNotFound();
            }
            return View(partner);
        }

        // POST: Partners/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            Partner partner = db.Partners.Find(id);
            db.Partners.Remove(partner);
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
