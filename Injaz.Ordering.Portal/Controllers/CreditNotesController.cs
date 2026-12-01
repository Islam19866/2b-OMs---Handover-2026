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

namespace Injaz.Ordering.Portal.Controllers
{
    public class CreditNotesController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: CreditNotes
        
            public ActionResult Index(int GroupId = 0)
            {
                if (GroupId > 0)
                {
                    ViewBag.GroupId = new SelectList(TargetManager.GetTargetGroups(), "Id", "Name", GroupId);
                    var creditNotes = db.CreditNotes.Where(c=>c.GroupId==GroupId).Include(c => c.AspNetUser).Include(c => c.Customer).Include(c => c.TargetGroup).Include(c => c.AspNetUser1);
                    return View(creditNotes.ToList());
                }
                else
                {
                    ViewBag.GroupId = new SelectList(TargetManager.GetTargetGroups(), "Id", "Name");

                    return View(new List<CreditNote>());
                }

            }
            
        

        // GET: CreditNotes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CreditNote creditNote = db.CreditNotes.Find(id);
            if (creditNote == null)
            {
                return HttpNotFound();
            }
            return View(creditNote);
        }

        // GET: CreditNotes/Create
        public ActionResult Create()
        {
            ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name");
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "Code");
            ViewBag.GroupId = new SelectList(db.TargetGroups, "Id", "Name");
            ViewBag.PostedBy = new SelectList(db.AspNetUsers, "Id", "Name");
            return View();
        }

        // POST: CreditNotes/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,CustomerId,Amount,Description,CreatedDate,CreatedBy,GroupId,IsPosted,PostedDate,PostedBy")] CreditNote creditNote)
        {
            if (ModelState.IsValid)
            {
                db.CreditNotes.Add(creditNote);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", creditNote.CreatedBy);
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "Code", creditNote.CustomerId);
            ViewBag.GroupId = new SelectList(db.TargetGroups, "Id", "Name", creditNote.GroupId);
            ViewBag.PostedBy = new SelectList(db.AspNetUsers, "Id", "Name", creditNote.PostedBy);
            return View(creditNote);
        }

        // GET: CreditNotes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CreditNote creditNote = db.CreditNotes.Find(id);
            if (creditNote == null)
            {
                return HttpNotFound();
            }
            ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", creditNote.CreatedBy);
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "Code", creditNote.CustomerId);
            ViewBag.GroupId = new SelectList(db.TargetGroups, "Id", "Name", creditNote.GroupId);
            ViewBag.PostedBy = new SelectList(db.AspNetUsers, "Id", "Name", creditNote.PostedBy);
            return View(creditNote);
        }

        // POST: CreditNotes/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,CustomerId,Amount,Description,CreatedDate,CreatedBy,GroupId,IsPosted,PostedDate,PostedBy")] CreditNote creditNote)
        {
            if (ModelState.IsValid)
            {
                db.Entry(creditNote).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", creditNote.CreatedBy);
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "Code", creditNote.CustomerId);
            ViewBag.GroupId = new SelectList(db.TargetGroups, "Id", "Name", creditNote.GroupId);
            ViewBag.PostedBy = new SelectList(db.AspNetUsers, "Id", "Name", creditNote.PostedBy);
            return View(creditNote);
        }

        // GET: CreditNotes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CreditNote creditNote = db.CreditNotes.Find(id);
            if (creditNote == null)
            {
                return HttpNotFound();
            }
            return View(creditNote);
        }

        // POST: CreditNotes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            CreditNote creditNote = db.CreditNotes.Find(id);
            db.CreditNotes.Remove(creditNote);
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
