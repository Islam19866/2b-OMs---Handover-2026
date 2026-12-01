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
    public class CompensationLinesController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: CompensationLines
        public ActionResult Index()
        {
            var compensationLines = db.CompensationLines.Include(c => c.Compensation).Include(c => c.Item);
            return View(compensationLines.ToList());
        }

        // GET: CompensationLines/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CompensationLine compensationLine = db.CompensationLines.Find(id);
            if (compensationLine == null)
            {
                return HttpNotFound();
            }
            return View(compensationLine);
        }

        // GET: CompensationLines/Create
        public ActionResult Create()
        {
            ViewBag.CompensationId = new SelectList(db.Compensations, "Id", "Name");
            ViewBag.ItemId = new SelectList(db.Items, "Code", "Name");
            return View();
        }

        // POST: CompensationLines/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,ItemId,CompensationId")] CompensationLine compensationLine)
        {
            if (ModelState.IsValid)
            {
                db.CompensationLines.Add(compensationLine);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CompensationId = new SelectList(db.Compensations, "Id", "Name", compensationLine.CompensationId);
            ViewBag.ItemId = new SelectList(db.Items, "Code", "Name", compensationLine.ItemId);
            return View(compensationLine);
        }

        // GET: CompensationLines/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CompensationLine compensationLine = db.CompensationLines.Find(id);
            if (compensationLine == null)
            {
                return HttpNotFound();
            }
            ViewBag.CompensationId = new SelectList(db.Compensations, "Id", "Name", compensationLine.CompensationId);
            ViewBag.ItemId = new SelectList(db.Items, "Code", "Name", compensationLine.ItemId);
            return View(compensationLine);
        }

        // POST: CompensationLines/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,ItemId,CompensationId")] CompensationLine compensationLine)
        {
            if (ModelState.IsValid)
            {
                db.Entry(compensationLine).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CompensationId = new SelectList(db.Compensations, "Id", "Name", compensationLine.CompensationId);
            ViewBag.ItemId = new SelectList(db.Items, "Code", "Name", compensationLine.ItemId);
            return View(compensationLine);
        }

        // GET: CompensationLines/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CompensationLine compensationLine = db.CompensationLines.Find(id);
            if (compensationLine == null)
            {
                return HttpNotFound();
            }
            return View(compensationLine);
        }

        // POST: CompensationLines/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            CompensationLine compensationLine = db.CompensationLines.Find(id);
            db.CompensationLines.Remove(compensationLine);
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
