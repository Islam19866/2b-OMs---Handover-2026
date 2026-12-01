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
    public class RolesActionsController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: RolesActions
        public ActionResult Index()
        {
            var rolesActions = db.RolesActions.Include(r => r.AspNetRole).Include(r => r.WorkflowAction);
            return View(rolesActions.ToList());
        }

        // GET: RolesActions/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RolesAction rolesAction = db.RolesActions.Find(id);
            if (rolesAction == null)
            {
                return HttpNotFound();
            }
            return View(rolesAction);
        }

        // GET: RolesActions/Create
        public ActionResult Create()
        {
            ViewBag.RoleId = new SelectList(db.AspNetRoles, "Id", "Name");
            ViewBag.ActionId = new SelectList(db.WorkflowActions, "Id", "Name");
            return View();
        }

        // POST: RolesActions/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,RoleId,ActionId")] RolesAction rolesAction)
        {
            if (ModelState.IsValid)
            {
                var roleActionInDb = db.RolesActions.FirstOrDefault(r => r.RoleId == rolesAction.RoleId && r.ActionId == rolesAction.ActionId);
                if(roleActionInDb!=null)
                {
                    ViewBag.msg = "Role Action Already Exist";
                    ViewBag.RoleId = new SelectList(db.AspNetRoles, "Id", "Name", rolesAction.RoleId);
                    ViewBag.ActionId = new SelectList(db.WorkflowActions, "Id", "Name", rolesAction.ActionId);
                    return View(rolesAction);
                }
                db.RolesActions.Add(rolesAction);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.RoleId = new SelectList(db.AspNetRoles, "Id", "Name", rolesAction.RoleId);
            ViewBag.ActionId = new SelectList(db.WorkflowActions, "Id", "Name", rolesAction.ActionId);
            return View(rolesAction);
        }

        // GET: RolesActions/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RolesAction rolesAction = db.RolesActions.Find(id);
            if (rolesAction == null)
            {
                return HttpNotFound();
            }
            ViewBag.RoleId = new SelectList(db.AspNetRoles, "Id", "Name", rolesAction.RoleId);
            ViewBag.ActionId = new SelectList(db.WorkflowActions, "Id", "Name", rolesAction.ActionId);
            return View(rolesAction);
        }

        // POST: RolesActions/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,RoleId,ActionId")] RolesAction rolesAction)
        {
            if (ModelState.IsValid)
            {
                db.Entry(rolesAction).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.RoleId = new SelectList(db.AspNetRoles, "Id", "Name", rolesAction.RoleId);
            ViewBag.ActionId = new SelectList(db.WorkflowActions, "Id", "Name", rolesAction.ActionId);
            return View(rolesAction);
        }

        // GET: RolesActions/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RolesAction rolesAction = db.RolesActions.Find(id);
            if (rolesAction == null)
            {
                return HttpNotFound();
            }
            return View(rolesAction);
        }

        // POST: RolesActions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            RolesAction rolesAction = db.RolesActions.Find(id);
            db.RolesActions.Remove(rolesAction);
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
