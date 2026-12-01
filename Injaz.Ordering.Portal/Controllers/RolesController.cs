using Injaz.Ordering.BusinessLayer;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.Context.DatabBases;
using Injaz.Ordering.Portal.Authorization;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Injaz.Ordering.Portal.Controllers
{
    public class RolesController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        [Auth]
        // GET: Roles
        public async Task<ActionResult> Index()
        {
            return View(db.AspNetRoles.ToList());
        }

        // GET: Roles/Details/5
        public async Task<ActionResult> Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AspNetRole aspNetRole = await db.AspNetRoles.FindAsync(id);
            if (aspNetRole == null)
            {
                return HttpNotFound();
            }
            return PartialView(aspNetRole);
        }

        // GET: Roles/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Roles/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Id,Name,CreatedOn,CreatedBy,Active,Description,Discriminator")] AspNetRole aspNetRole)
        {
            if (ModelState.IsValid)
            {
                var role = db.AspNetRoles.FirstOrDefault(i => i.Name == aspNetRole.Name);

                if (role != null)
                {
                    ModelState.AddModelError("", "الصلاحيه موجوده بالفعل");
                    return View();
                }

                aspNetRole.Id = Guid.NewGuid().ToString();
                aspNetRole.Active = true;
                aspNetRole.CreatedOn = DateTime.Now;
                aspNetRole.CreatedBy = User.Identity.GetUserId();
                db.AspNetRoles.Add(aspNetRole);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(aspNetRole);
        }

        public ActionResult Activate(string id, bool active)
        {

            var role = db.AspNetRoles.Find(id);
            ViewBag.UsersExist = role.AspNetUsers.Count > 0 ? true : false;
            role.Active = active;
            return View(role);



        }

        [HttpPost]
        public ActionResult Activate(AspNetRole role)
        {

            var currentRole = db.AspNetRoles.Find(role.Id);


            currentRole.Active = role.Active;

            db.SaveChanges();

            return RedirectToAction("Index");

        }
        // GET: Roles/Edit/5
        public async Task<ActionResult> Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AspNetRole aspNetRole = await db.AspNetRoles.FindAsync(id);
            if (aspNetRole == null)
            {
                return HttpNotFound();
            }
            return PartialView(aspNetRole);
        }

        // POST: Roles/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id,Name,CreatedOn,CreatedBy,Active,Description,Discriminator")] AspNetRole aspNetRole)
        {
            if (ModelState.IsValid)
            {

                var roleName = db.AspNetRoles.FirstOrDefault(i => i.Name == aspNetRole.Name);

                if (roleName != null)
                {
                    ModelState.AddModelError("", "الصلاحيه موجوده بالفعل");
                    return View();
                }
                var role = db.AspNetRoles.Find(aspNetRole.Id);

                role.Description = aspNetRole.Description;
                role.Name = aspNetRole.Name;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(aspNetRole);
        }

        public async Task<ActionResult> RolePermission()
        {
            var Roles = db.AspNetRoles.ToList();
            ViewBag.SubMenus = null;
            ViewBag.RoleLsit = new SelectList(Roles, "Id", "Name");
            return View(Roles);
        }

        [HttpPost]
        public async Task<ActionResult> RolePermission(string roleId, List<SubMenuModel> menus)
        {

            var selectedMenus = menus.Where(i => i.Selected).Select(o => o.Id);

            if (selectedMenus.Count() > 0)
            {
                var submenus = db.SubMenus.Where(i => selectedMenus.Contains(i.Id) && !i.AspNetRoles.Any(j => j.Id == roleId && selectedMenus.Contains(i.Id)));
                var role = await db.AspNetRoles.FindAsync(roleId);
                role.SubMenus.Clear();
                db.SaveChanges();
                foreach (var item in submenus)
                {
                    role.SubMenus.Add(item);
                }
                await db.SaveChangesAsync();
            }
            var selected = await Task.Run(() => UserRoleManager.GetRoleMenusByRoleId(roleId));
            ViewBag.SubMenus = selected;
            var Roles = db.AspNetRoles.ToList();
            ViewBag.RoleLsit = new SelectList(Roles, "Id", "Name", null);
            return View(Roles);
        }
        public async Task<ActionResult> RoleList(string RoleId)
        {
            var menus = new List<SubMenuModel>();
            if (!string.IsNullOrEmpty(RoleId))
            {
                menus = await Task.Run(() => UserRoleManager.GetRoleMenusByRoleId(RoleId));
            }
            return PartialView(menus);
        }

        // GET: Roles/Delete/5
        public async Task<ActionResult> Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AspNetRole aspNetRole = await db.AspNetRoles.FindAsync(id);
            if (aspNetRole == null)
            {
                return HttpNotFound();
            }
            return PartialView(aspNetRole);
        }

        // POST: Roles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            try
            {
                AspNetRole aspNetRole = db.AspNetRoles.Find(id);
                aspNetRole.Active = false;
                await db.SaveChangesAsync();

            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage);
                    }
                }

            }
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