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
    public class TargetGroupsController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: TargetGroups
        public ActionResult Index()
        {
            var targetGroups = db.TargetGroups.Include(t => t.AspNetUser).Include(t => t.AspNetUser1);
            return View(targetGroups.ToList());
        }

        // GET: TargetGroups/Details/5
        public ActionResult Details(int? id , string ErrorMessage)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ViewBag.ErrorMessage = ErrorMessage;
            TargetGroup targetGroup = db.TargetGroups.Find(id);
            if (targetGroup == null)
            {
                return HttpNotFound();
            }
            return View(targetGroup);
        }

        public ActionResult ActivateTargetGroup(int id)
        {
            try
            {
                TargetManager.UpdateTargetGroupStatus(id,2);
                return RedirectToAction("Details", new { id = id });
            }
            catch (Exception ex)
            {
                return RedirectToAction("Details", new { id = id, errorMessage = ex.Message });
            }
        }

        public ActionResult CalculateCustomerTarget(int id)
        {
            try
            {
               TargetManager.CalculateCustomerTargetByGroupId(id);
                TargetManager.UpdateTargetGroupStatus(id, 3);
                return RedirectToAction("Details", new { id = id });
            }
            catch (Exception ex)
            {
                return RedirectToAction("Details", new { id = id, errorMessage = ex.Message });
            }
        }

       
        public ActionResult CalculateIncentives(int id)
        {
            try
            {
            IncentiveManager.CalculateCustomerIncentive(id, User.Identity.GetUserId());
                TargetManager.UpdateTargetGroupStatus(id, 4);
                return RedirectToAction("Details",new {id=id });
            }
            catch (Exception ex)
            {

              return  RedirectToAction("Details", new { id = id , errorMessage=ex.Message });
            }
        }

     
        public ActionResult PostIncentives(int id)
        {
            try
            {
                IncentiveManager.PostCustomerIncentive(id, User.Identity.GetUserId());
                TargetManager.UpdateTargetGroupStatus(id, 5,true);
                return RedirectToAction("Details", new { id = id });
            }
            catch (Exception ex)
            {

                return RedirectToAction("Details", new { id = id, errorMessage = ex.Message });
            }
        }


       
        public ActionResult RollbackCustomerIncentives(int id)
        {
            try
            {
                IncentiveManager.RollbackCustomerIncentive(id, User.Identity.GetUserId());
                TargetManager.UpdateTargetGroupStatus(id, 3);
                return RedirectToAction("Details", new { id = id });
            }
            catch (Exception ex)
            {

                return RedirectToAction("Details", new { id = id, errorMessage = ex.Message });
            }
        }

        // GET: TargetGroups/Create
        public ActionResult Create()
        {
     
            return View();
        }

        // POST: TargetGroups/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Name,Year,Month")] TargetGroup targetGroup)
        {
            targetGroup.CreatedBy = User.Identity.GetUserId();
            targetGroup.CreatedDate = DateTime.Now;
            targetGroup.StatusId = 1;
            if (ModelState.IsValid)
            {
                db.TargetGroups.Add(targetGroup);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

             
            return View(targetGroup);
        }

        // GET: TargetGroups/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TargetGroup targetGroup = db.TargetGroups.Find(id);
            if (targetGroup == null)
            {
                return HttpNotFound();
            }
            
            return View(targetGroup);
        }

        // POST: TargetGroups/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name,Year,Month")] TargetGroup targetGroup)
        {
            if (ModelState.IsValid)
            {
                TargetGroup newTargetGroup =  db.TargetGroups.Find(targetGroup.Id);
                newTargetGroup.Name = targetGroup.Name;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
             
            return View(targetGroup);
        }


        // GET: TargetGroups/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TargetGroup targetGroup = db.TargetGroups.Find(id);
            if (targetGroup == null)
            {
                return HttpNotFound();
            }
            return View(targetGroup);
        }

        // POST: TargetGroups/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            TargetGroup targetGroup = db.TargetGroups.Find(id);
            db.TargetGroups.Remove(targetGroup);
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
