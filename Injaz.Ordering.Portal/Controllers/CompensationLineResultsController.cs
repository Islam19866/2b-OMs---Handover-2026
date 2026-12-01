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

namespace Injaz.Ordering.Portal.Controllers
{
    public class CompensationLineResultsController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: CompensationLineResults
        public ActionResult Index()
        {
      
            var compensationLineResults = db.CompensationLineResults.Include(c => c.CompensationLine).Include(c => c.Customer);
            return View(compensationLineResults.ToList());
        }

        // GET: CompensationLineResults

        public ActionResult GetLines(int CompensationId)
        {
            var compensationLineResults = db.CompensationLineResults.Where(c=>c.CompensationLine.CompensationId==CompensationId).Include(c => c.CompensationLine).Include(c => c.Customer);
            return View(compensationLineResults.ToList());
        }
        // GET: CompensationLineResults/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CompensationLineResult compensationLineResult = db.CompensationLineResults.Find(id);
            if (compensationLineResult == null)
            {
                return HttpNotFound();
            }
            return View(compensationLineResult);
        }

        // GET: CompensationLineResults/Create
        public ActionResult Create()
        {
            ViewBag.CompensationLineId = new SelectList(db.CompensationLines, "Id", "ItemId");
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "Code");
            return View();
        }

        // POST: CompensationLineResults/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,CustomerId,CompensationLineId,Stock,Serials,ImageUrl")] CompensationLineResult compensationLineResult)
        {
            if (ModelState.IsValid)
            {
                db.CompensationLineResults.Add(compensationLineResult);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CompensationLineId = new SelectList(db.CompensationLines, "Id", "ItemId", compensationLineResult.CompensationLineId);
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "Code", compensationLineResult.CustomerId);
            return View(compensationLineResult);
        }

        // GET: CompensationLineResults/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CompensationLineResult compensationLineResult = db.CompensationLineResults.Find(id);
            if (compensationLineResult == null)
            {
                return HttpNotFound();
            }
            ViewBag.CompensationLineId = new SelectList(db.CompensationLines, "Id", "ItemId", compensationLineResult.CompensationLineId);
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "Code", compensationLineResult.CustomerId);
            return View(compensationLineResult);
        }

        // POST: CompensationLineResults/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,CustomerId,CompensationLineId,Stock,Serials,ImageUrl")] CompensationLineResult compensationLineResult)
        {
            if (ModelState.IsValid)
            {
                db.Entry(compensationLineResult).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CompensationLineId = new SelectList(db.CompensationLines, "Id", "ItemId", compensationLineResult.CompensationLineId);
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "Code", compensationLineResult.CustomerId);
            return View(compensationLineResult);
        }

        // GET: CompensationLineResults/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CompensationLineResult compensationLineResult = db.CompensationLineResults.Find(id);
            if (compensationLineResult == null)
            {
                return HttpNotFound();
            }
            return View(compensationLineResult);
        }

        // POST: CompensationLineResults/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            CompensationLineResult compensationLineResult = db.CompensationLineResults.Find(id);
            db.CompensationLineResults.Remove(compensationLineResult);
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
