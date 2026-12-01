using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Injaz.Ordering.Context.DatabBases;

namespace Injaz.Ordering.Portal.Controllers
{
    public class TargetSalesPersonsController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: TargetSalesPersons
        public ActionResult Index()
        {
            var targetSalesPersons = db.TargetSalesPersons.Include(t => t.AspNetUser).Include(t => t.AspNetUser1).Include(t => t.TargetType1);
            return View(targetSalesPersons.ToList());
        }

        // GET: TargetSalesPersons/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TargetSalesPerson targetSalesPerson = db.TargetSalesPersons.Find(id);
            if (targetSalesPerson == null)
            {
                return HttpNotFound();
            }
            return View(targetSalesPerson);
        }

        // GET: TargetSalesPersons/Create
        public ActionResult Create()
        {
            ViewBag.SalesPersonId = new SelectList(db.AspNetUsers, "Id", "Name");
            ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name");
            ViewBag.TargetType = new SelectList(db.TargetTypes, "Id", "Code");
            return View();
        }

        // POST: TargetSalesPersons/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,SalesPersonId,TargetYear,TargetMonth,ItemScope,ItemValue,RequiredValue,AcheivedValue,CreatedDate,CreatedBy,ModifiedDate,ModifiedBy,TargetType,IsClosed,ClosedDate")] TargetSalesPerson targetSalesPerson)
        {
            if (ModelState.IsValid)
            {
                db.TargetSalesPersons.Add(targetSalesPerson);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.SalesPersonId = new SelectList(db.AspNetUsers, "Id", "Name", targetSalesPerson.SalesPersonId);
            ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name", targetSalesPerson.ModifiedBy);
            ViewBag.TargetType = new SelectList(db.TargetTypes, "Id", "Code", targetSalesPerson.TargetType);
            return View(targetSalesPerson);
        }

        // GET: TargetSalesPersons/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TargetSalesPerson targetSalesPerson = db.TargetSalesPersons.Find(id);
            if (targetSalesPerson == null)
            {
                return HttpNotFound();
            }
            ViewBag.SalesPersonId = new SelectList(db.AspNetUsers, "Id", "Name", targetSalesPerson.SalesPersonId);
            ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name", targetSalesPerson.ModifiedBy);
            ViewBag.TargetType = new SelectList(db.TargetTypes, "Id", "Code", targetSalesPerson.TargetType);
            return View(targetSalesPerson);
        }

        // POST: TargetSalesPersons/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,SalesPersonId,TargetYear,TargetMonth,ItemScope,ItemValue,RequiredValue,AcheivedValue,CreatedDate,CreatedBy,ModifiedDate,ModifiedBy,TargetType,IsClosed,ClosedDate")] TargetSalesPerson targetSalesPerson)
        {
            if (ModelState.IsValid)
            {
                db.Entry(targetSalesPerson).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.SalesPersonId = new SelectList(db.AspNetUsers, "Id", "Name", targetSalesPerson.SalesPersonId);
            ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name", targetSalesPerson.ModifiedBy);
            ViewBag.TargetType = new SelectList(db.TargetTypes, "Id", "Code", targetSalesPerson.TargetType);
            return View(targetSalesPerson);
        }

        // GET: TargetSalesPersons/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TargetSalesPerson targetSalesPerson = db.TargetSalesPersons.Find(id);
            if (targetSalesPerson == null)
            {
                return HttpNotFound();
            }
            return View(targetSalesPerson);
        }

        // POST: TargetSalesPersons/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long id)
        {
            TargetSalesPerson targetSalesPerson = db.TargetSalesPersons.Find(id);
            db.TargetSalesPersons.Remove(targetSalesPerson);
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
