using System;
using System.Collections.Generic;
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
    [Auth]
    public class GovernratesController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: Governrates
        public ActionResult Index()
        {
            var governrates = db.Governrates.Include(g => g.Region);
            return View(governrates.ToList());
        }

        // GET: Governrates/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Governrate governrate = db.Governrates.Find(id);
            if (governrate == null)
            {
                return HttpNotFound();
            }
            return View(governrate);
        }

        // GET: Governrates/Create
        public ActionResult Create()
        {
            ViewBag.RegionId = new SelectList(db.Regions, "Id", "Name");
            return View();
        }

        // POST: Governrates/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,RegionId,Name,Description")] Governrate governrate)
        {
            if (ModelState.IsValid)
            {
                db.Governrates.Add(governrate);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.RegionId = new SelectList(db.Regions, "Id", "Name", governrate.RegionId);
            return View(governrate);
        }

        // GET: Governrates/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Governrate governrate = db.Governrates.Find(id);
            if (governrate == null)
            {
                return HttpNotFound();
            }
            ViewBag.RegionId = new SelectList(db.Regions, "Id", "Name", governrate.RegionId);
            return View(governrate);
        }

        // POST: Governrates/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,RegionId,Name,Description")] Governrate governrate)
        {
            if (ModelState.IsValid)
            {
                db.Entry(governrate).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.RegionId = new SelectList(db.Regions, "Id", "Name", governrate.RegionId);
            return View(governrate);
        }

        // GET: Governrates/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Governrate governrate = db.Governrates.Find(id);
            if (governrate == null)
            {
                return HttpNotFound();
            }
            return View(governrate);
        }

        // POST: Governrates/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Governrate governrate = db.Governrates.Find(id);
            db.Governrates.Remove(governrate);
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
