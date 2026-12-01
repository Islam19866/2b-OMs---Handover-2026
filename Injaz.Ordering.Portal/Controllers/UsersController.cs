using BusinessLayer.Utilities;
using Injaz.Ordering.BusinessLayer;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.BusinessLayer.Managers;
using Injaz.Ordering.Context.DatabBases;
using Injaz.Ordering.Portal.Authorization;
using Injaz.Ordering.Portal.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Injaz.Ordering.Portal.Controllers
{
    public class UsersController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        [Auth]
        // GET: Users
        public async Task<ActionResult> Index()
        {

            var user = User.Identity.GetUserId();
            IEnumerable<AccountModel> accounts = await Task.Run(() => AccountManager.GetAllAccounts(user));
            return View(accounts);
        }

        // GET: Users/Details/5
        public async Task<ActionResult> Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AspNetUser aspNetUser = await db.AspNetUsers.FindAsync(id);
            if (aspNetUser == null)
            {
                return HttpNotFound();
            }
            return PartialView(aspNetUser);
        }

        //GET: Users/Create
        public ActionResult Create()
        {
            ViewBag.PartnerId = new SelectList(db.Partners, "Code", "Name");
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "ShopName");
            return PartialView();
        }
        [HttpGet]
        public ActionResult ResetPassword(string id)
        {
            var user = db.AspNetUsers.Find(id);
            ReSetPasswordViewModel model = new ReSetPasswordViewModel()
            {
                UserId = id,
                Name = user.Name
            };
            return PartialView(model);
        }
        public async Task<ActionResult> UserAccount()
        {

            var user = User.Identity.GetUserId();
            IEnumerable<AccountModel> accounts = await Task.Run(() => AccountManager.GetcurrentAccount(user));
            return View(accounts);
        }
        [HttpPost]
        public ActionResult ResetPassword(ReSetPasswordViewModel model)
        {

            var rem = UserManager.RemovePassword(model.UserId);
            var result = UserManager.AddPassword(model.UserId, model.NewPassword);
            if (result.Succeeded)
            {
                AspNetUser aspNetUser = db.AspNetUsers.Find(model.UserId);
                if(aspNetUser!=null & aspNetUser.CustomerId !=null)
                     NotificationManager.sendSMSAsync(aspNetUser.PhoneNumber, model.NewPassword);
                return RedirectToAction("Index");
            }
            else
            {
                AddErrors(result);
                var user = db.AspNetUsers.Find(model.UserId);
                ReSetPasswordViewModel vm = new ReSetPasswordViewModel()
                {
                    UserId = model.UserId,
                    Name = user.Name
                };

                return View(vm);


            }

        }


        public ActionResult Activate(string id, bool active)
        {

            var user = db.AspNetUsers.Find(id);
            //ViewBag.UsersExist = role.AspNetUsers.Count > 0 ? true : false;
            user.Active = active;
            var currentUser = MyMapper.Map<AspNetUser, AccountModel>(user);
            return View(currentUser);



        }

        [HttpPost]
        public ActionResult Activate(AccountModel model)
        {

            var currentRole = db.AspNetUsers.Find(model.Id);


            currentRole.Active = model.Active;

            db.SaveChanges();

            return RedirectToAction("Index");

        }

        // POST: Users/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(RegisterViewModel model)
        {
            ViewBag.PartnerId = new SelectList(db.Partners, "Code", "Name");

            if (ModelState.IsValid)
            {

               
                var user = new ApplicationUser { UserName = model.Username, PhoneNumber = model.PhoneNumber, Name = model.Name, Email = model.Email, Active = true ,PartnerId=model.PartnerId,IsFullAccess= model .IsFullAccess , CustomerId=model.CustomerId };
                 
                var userByName = UserManager.FindByName(model.Name);

                if (userByName != null)
                {
                    ViewBag.PartnerId = new SelectList(db.Partners, "Code", "Name", model.PartnerId);
                    ViewBag.CustomerId = new SelectList(db.Customers, "Id", "ShopName", model.CustomerId);

                    ModelState.AddModelError("", "Name Already Exist");
                    return View(model);
                }


                //var userByEmail = UserManager.FindByEmail(model.Email);
                //if (userByEmail != null)
                //{
                //    ModelState.AddModelError("", "Email Already Exist");
                //    return View(model);
                //}

                var userByUsername = db.AspNetUsers.FirstOrDefault(i => i.UserName == model.Username);
                if (userByUsername != null)
                {
                    ViewBag.PartnerId = new SelectList(db.Partners, "Code", "Name", model.PartnerId);
                    ViewBag.CustomerId = new SelectList(db.Customers, "Id", "ShopName", model.CustomerId);

                    ModelState.AddModelError("", "User Name Already Exist");
                    return View(model);
                }


                var result = await UserManager.CreateAsync(user, model.Password);
                if (!result.Succeeded)
                {
                    ViewBag.PartnerId = new SelectList(db.Partners, "Code", "Name", model.PartnerId);
                    ViewBag.CustomerId = new SelectList(db.Customers, "Id", "ShopName", model.CustomerId);

                    AddErrors(result);
                    return View(model);
                }
                else
                {
         //         NotificationManager.sendSMSAsync(model.PhoneNumber, "Your password is :" + model.Password);
                    return RedirectToAction("Index");

                 
                }
                //  var result = await UserManager.CreateAsync(user, model.Password);


            }

            // If we got this far, something failed, redisplay form
            ViewBag.PartnerId = new SelectList(db.Partners, "Code", "Name", model.PartnerId);
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "ShopName", model.CustomerId);

            return View(model);

        }

        // GET: Users/Edit/5
        public async Task<ActionResult> Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AspNetUser aspNetUser = await db.AspNetUsers.FindAsync(id);
            RegisterViewModel model = new RegisterViewModel()
            {
                Username = aspNetUser.UserName,
                Email = aspNetUser.Email,
                PhoneNumber = aspNetUser.PhoneNumber,
                PartnerId= aspNetUser.PartnerId,
                Name = aspNetUser.Name,
                Id=aspNetUser.Id,
                IsFullAccess= aspNetUser.IsFullAccess


            };
            if (model == null)
            {
                return HttpNotFound();
            }
            ViewBag.PartnerId = new SelectList(db.Partners, "Code", "Name", model.PartnerId);
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "ShopName",model.CustomerId);
            return View(model);
        }

       
        [HttpGet]
        public async Task<ActionResult> AssignRoles(string Username)
        {
            List<RoleModel> roleList = new List<RoleModel>();
            ViewBag.Username = Username;

            var selectedRoles = db.AspNetUsers.FirstOrDefault(i => i.UserName == Username).AspNetRoles;
            var activeRoles = selectedRoles.Where(i => i.Active.HasValue && i.Active.Value);

            var selectedIds = activeRoles.Select(i => i.Id);
            var nonSeleted = db.AspNetRoles.Where(i => i.Active.HasValue && i.Active.Value && !selectedIds.Contains(i.Id));

            foreach (var item in activeRoles)
            {
                roleList.Add(new RoleModel()
                {
                    Id = item.Id,
                    Name = item.Name,
                    Description = item.Description,
                    Selected = true
                });
            }

            foreach (var item in nonSeleted)
            {

                roleList.Add(new RoleModel()
                {
                    Id = item.Id,
                    Name = item.Name,
                    Description = item.Description,
                    Selected = false
                });


            }

            return View(roleList);
        }

        [HttpPost]
        public async Task<ActionResult> AssignRoles(string Username, List<RoleModel> roles)
        {

            var selectedRoleModel = roles.Where(r => r.Selected).Select(i => i.Id);
            var selectedRoles = db.AspNetRoles.Where(i => selectedRoleModel.Contains(i.Id));

            var user = db.AspNetUsers.FirstOrDefault(i => i.UserName == Username);
            user.AspNetRoles.Clear();
            user.AspNetRoles = selectedRoles.ToList();

            await db.SaveChangesAsync();
            //var roles = await db.AspNetRoles.ToListAsync();
            return RedirectToAction("Index");
        }

        // POST: Users/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(RegisterViewModel model)
        {
            ViewBag.PartnerId = new SelectList(db.Partners, "Code", "Name", model.PartnerId);
            var user = db.AspNetUsers.FirstOrDefault(i => i.Id == model.Id);
          
            //var userByName = UserManager.FindByName(model.Name);

            //if (userByName != null)
            //{
            //    ModelState.AddModelError("", "Name Already Exist");
            //    return View(model);
            //}


            //var userByEmail = UserManager.FindByEmail(model.Email);
            //if (userByEmail != null)
            //{
            //    ModelState.AddModelError("", "Email Already Exist");
            //    return View(model);
            //}




            user.Name = model.Name;
            user.UserName = model.Username;
            user.PhoneNumber = model.PhoneNumber;
            user.Email = model.Email;
            user.IsFullAccess = model.IsFullAccess;
            user.PartnerId = model.PartnerId;
            user.CustomerId = model.CustomerId;
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: Users/Delete/5
        public async Task<ActionResult> Delete(string Username)
        {
            if (Username == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AspNetUser aspNetUser = db.AspNetUsers.FirstOrDefault(i => i.UserName == Username);
            RegisterViewModel model = new RegisterViewModel()
            {
                Username = aspNetUser.UserName,
                Email = aspNetUser.Name,
                PhoneNumber = aspNetUser.PhoneNumber,
              
                Name = aspNetUser.Name


            };

            if (aspNetUser == null)
            {
                return HttpNotFound();
            }
            return PartialView(model);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string Username)
        {
            AspNetUser aspNetUser = db.AspNetUsers.FirstOrDefault(i => i.UserName == Username);
            aspNetUser.Active = false;
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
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