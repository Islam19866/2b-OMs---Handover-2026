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
    public class WarehousesController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: Warehouses
        public ActionResult Index()
        {
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            if (user.IsFullAccess == true)
            {
                return View(db.Warehouses.ToList());
            }
            else
            {
                var whList = db.Warehouses.Where(wh => wh.Code == user.Partner.InventWarehouseId).ToList();
                return View(whList);
            }
               
        }

        // GET: Warehouses/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Warehouse warehouse = db.Warehouses.Find(id);
            if (warehouse == null)
            {
                return HttpNotFound();
            }
            return View(warehouse);
        }

        // GET: Warehouses/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Warehouses/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Code,Name,IsActive")] Warehouse warehouse)
        {
            if (ModelState.IsValid)
            {
                var whindb = db.Warehouses.FirstOrDefault(wh=>wh.Code== warehouse.Code);
                if(whindb!=null)
                {
                    ViewBag.msg = "Warehouse Code Already Exist";
                    return View(warehouse);
                }
                warehouse.CreatedBy = User.Identity.GetUserId();
                warehouse.CreatedDate = DateTime.Now;
                db.Warehouses.Add(warehouse);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(warehouse);
        }

        // GET: Warehouses/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Warehouse warehouse = db.Warehouses.Find(id);
            if (warehouse == null)
            {
                return HttpNotFound();
            }
            return View(warehouse);
        }

        // POST: Warehouses/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Code,Name,IsActive,CreatedBy,CreatedDate")] Warehouse warehouse)
        {
            if (ModelState.IsValid)
            {
                db.Entry(warehouse).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(warehouse);
        }

        // GET: Warehouses/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Warehouse warehouse = db.Warehouses.Find(id);
            if (warehouse == null)
            {
                return HttpNotFound();
            }
            return View(warehouse);
        }

        // POST: Warehouses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            Warehouse warehouse = db.Warehouses.Find(id);
            db.Warehouses.Remove(warehouse);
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
