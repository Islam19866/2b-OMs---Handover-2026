using Injaz.Ordering.Context.DatabBases;
using Injaz.Ordering.Portal.Authorization;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Injaz.Ordering.Portal.Controllers
{
    [Auth]
    public class SubMenusController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: SubMenus
        public async Task<ActionResult> Index()
        {
            var subMenus = db.SubMenus.Include(s => s.Menu);
            return View(subMenus.ToList());
        }

        // GET: SubMenus/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SubMenu subMenu = await db.SubMenus.FindAsync(id);
            if (subMenu == null)
            {
                return HttpNotFound();
            }
            return PartialView(subMenu);
        }

        // GET: SubMenus/Create
        public ActionResult Create()
        {
            ViewBag.MenuId = new SelectList(db.Menus, "Id", "EnName");
            return PartialView();
        }

        // POST: SubMenus/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(SubMenu subMenu)
        {
            if (ModelState.IsValid)
            {
                db.SubMenus.Add(subMenu);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.MenuId = new SelectList(db.Menus, "Id", "EnName", subMenu.MenuId);
            return View(subMenu);
        }

        // GET: SubMenus/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SubMenu subMenu = await db.SubMenus.FindAsync(id);
            if (subMenu == null)
            {
                return HttpNotFound();
            }
            ViewBag.MenuId = new SelectList(db.Menus, "Id", "EnName", subMenu.MenuId);
            return PartialView(subMenu);
        }

        // POST: SubMenus/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id,MenuId,Controller,Action,EnName,ArName,OrderNumber,icon")] SubMenu subMenu)
        {
            if (ModelState.IsValid)
            {
                db.Entry(subMenu).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.MenuId = new SelectList(db.Menus, "Id", "EnName", subMenu.MenuId);
            return View(subMenu);
        }

        // GET: SubMenus/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SubMenu subMenu = await db.SubMenus.FindAsync(id);
            if (subMenu == null)
            {
                return HttpNotFound();
            }
            return PartialView(subMenu);
        }

        // POST: SubMenus/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            SubMenu subMenu = await db.SubMenus.FindAsync(id);
            db.SubMenus.Remove(subMenu);
            await db.SaveChangesAsync();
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