using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Injaz.Ordering.BusinessLayer.Managers;
using Injaz.Ordering.Context.DatabBases;
using Microsoft.AspNet.Identity;

namespace Injaz.Ordering.Portal.Controllers
{
    public class TargetIncentivesController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: TargetIncentives
        public ActionResult Index()
        {
            var targetIncentives = db.TargetIncentives.Include(t => t.AspNetUser).Include(t => t.TargetGroup);
            return View(targetIncentives.ToList());
        }

        // GET: TargetIncentives/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TargetIncentive targetIncentive = db.TargetIncentives.Find(id);
            if (targetIncentive == null)
            {
                return HttpNotFound();
            }
            return View(targetIncentive);
        }

        // GET: TargetIncentives/Create
        public ActionResult Create()
        {
           
            ViewBag.GroupId = new SelectList(TargetManager.GetTargetGroups(), "Id", "Name");
            return View();
        }

        // POST: TargetIncentives/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,GroupId,ValueFrom,ValueTo,Amount,CreatedDate,CreatedBy")] TargetIncentive targetIncentive)
        {
            targetIncentive.CreatedBy = User.Identity.GetUserId();
            targetIncentive.CreatedDate = DateTime.Now;
            if (ModelState.IsValid)
            {
                db.TargetIncentives.Add(targetIncentive);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            
            ViewBag.GroupId = new SelectList(db.TargetGroups, "Id", "Name", targetIncentive.GroupId);
 
            return View(targetIncentive);
        }

        // GET: TargetIncentives/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TargetIncentive targetIncentive = db.TargetIncentives.Find(id);
            if (targetIncentive == null)
            {
                return HttpNotFound();
            }
           // ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", targetIncentive.CreatedBy);
            ViewBag.GroupId = new SelectList(db.TargetGroups, "Id", "Name", targetIncentive.GroupId);
            return View(targetIncentive);
        }

        // POST: TargetIncentives/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,GroupId,ValueFrom,ValueTo,Amount,CreatedDate,CreatedBy")] TargetIncentive targetIncentive)
        {
            if (ModelState.IsValid)
            {
                db.Entry(targetIncentive).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
           // ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", targetIncentive.CreatedBy);
            ViewBag.GroupId = new SelectList(db.TargetGroups, "Id", "Name", targetIncentive.GroupId);
            return View(targetIncentive);
        }

        // GET: TargetIncentives/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TargetIncentive targetIncentive = db.TargetIncentives.Find(id);
            if (targetIncentive == null)
            {
                return HttpNotFound();
            }
            return View(targetIncentive);
        }

        // POST: TargetIncentives/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            TargetIncentive targetIncentive = db.TargetIncentives.Find(id);
            db.TargetIncentives.Remove(targetIncentive);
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
