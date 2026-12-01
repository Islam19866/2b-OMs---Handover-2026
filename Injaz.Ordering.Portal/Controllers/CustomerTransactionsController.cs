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
    public class CustomerTransactionsController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: CustomerTransactions
        public ActionResult Index()
        {
            var customerTransactions = db.CustomerTransactions.Include(c => c.AspNetUser).Include(c => c.Customer).Include(c => c.CustomerTransactionType);
            return View(customerTransactions.ToList());
        }

        // GET: CustomerTransactions/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CustomerTransaction customerTransaction = db.CustomerTransactions.Find(id);
            if (customerTransaction == null)
            {
                return HttpNotFound();
            }
            return View(customerTransaction);
        }

        // GET: CustomerTransactions/Create
        public ActionResult Create()
        {
            ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name");
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "Code");
            ViewBag.TransactionType = new SelectList(db.CustomerTransactionTypes, "Code", "Name");
            return View();
        }

        // POST: CustomerTransactions/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,CreatedBy,CreatedDate,CustomerId,Amount,Ref,TransactionType")] CustomerTransaction customerTransaction)
        {
            if (ModelState.IsValid)
            {
                db.CustomerTransactions.Add(customerTransaction);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", customerTransaction.CreatedBy);
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "Code", customerTransaction.CustomerId);
            ViewBag.TransactionType = new SelectList(db.CustomerTransactionTypes, "Code", "Name", customerTransaction.TransactionType);
            return View(customerTransaction);
        }

        // GET: CustomerTransactions/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CustomerTransaction customerTransaction = db.CustomerTransactions.Find(id);
            if (customerTransaction == null)
            {
                return HttpNotFound();
            }
            ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", customerTransaction.CreatedBy);
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "Code", customerTransaction.CustomerId);
            ViewBag.TransactionType = new SelectList(db.CustomerTransactionTypes, "Code", "Name", customerTransaction.TransactionType);
            return View(customerTransaction);
        }

        // POST: CustomerTransactions/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,CreatedBy,CreatedDate,CustomerId,Amount,Ref,TransactionType")] CustomerTransaction customerTransaction)
        {
            if (ModelState.IsValid)
            {
                db.Entry(customerTransaction).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", customerTransaction.CreatedBy);
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "Code", customerTransaction.CustomerId);
            ViewBag.TransactionType = new SelectList(db.CustomerTransactionTypes, "Code", "Name", customerTransaction.TransactionType);
            return View(customerTransaction);
        }

        // GET: CustomerTransactions/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CustomerTransaction customerTransaction = db.CustomerTransactions.Find(id);
            if (customerTransaction == null)
            {
                return HttpNotFound();
            }
            return View(customerTransaction);
        }

        // POST: CustomerTransactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            CustomerTransaction customerTransaction = db.CustomerTransactions.Find(id);
            db.CustomerTransactions.Remove(customerTransaction);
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
