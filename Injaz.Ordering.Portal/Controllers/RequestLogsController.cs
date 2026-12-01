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
    public class RequestLogsController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: RequestLogs
        public ActionResult Index()
        {
            
            DateTime dtFrom = DateTime.Now.AddDays(-2);
            DateTime  dtto = DateTime.Today;
            var requests = db.RequestLogs.Where(s => DbFunctions.TruncateTime(s.Time) >= DbFunctions.TruncateTime(dtFrom)
                                   && DbFunctions.TruncateTime(s.Time) <= DbFunctions.TruncateTime(dtto));
            return View(requests);
        }

        //// GET: RequestLogs/Details/5
        //public ActionResult Details(long? id)
        //{
        //    if (id == null)
        //    {
        //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        //    }
        //    RequestLog requestLog = db.RequestLogs.Find(id);
        //    if (requestLog == null)
        //    {
        //        return HttpNotFound();
        //    }
        //    return View(requestLog);
        //}

        public ActionResult Details(string reference)
        {
            if (reference == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RequestLog requestLog = db.RequestLogs.Where(l=>l.Reference==reference).OrderByDescending(l=>l.Time).FirstOrDefault();
            if (requestLog == null)
            {
                return HttpNotFound();
            }
            return View(requestLog);
        }




        // GET: RequestLogs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: RequestLogs/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Source,Request,Time,Response,CreatedBy,Reference")] RequestLog requestLog)
        {
            if (ModelState.IsValid)
            {
                db.RequestLogs.Add(requestLog);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(requestLog);
        }

        // GET: RequestLogs/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RequestLog requestLog = db.RequestLogs.Find(id);
            if (requestLog == null)
            {
                return HttpNotFound();
            }
            return View(requestLog);
        }

        // POST: RequestLogs/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Source,Request,Time,Response,CreatedBy,Reference")] RequestLog requestLog)
        {
            if (ModelState.IsValid)
            {
                db.Entry(requestLog).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(requestLog);
        }

        // GET: RequestLogs/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RequestLog requestLog = db.RequestLogs.Find(id);
            if (requestLog == null)
            {
                return HttpNotFound();
            }
            return View(requestLog);
        }

        // POST: RequestLogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long id)
        {
            RequestLog requestLog = db.RequestLogs.Find(id);
            db.RequestLogs.Remove(requestLog);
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
