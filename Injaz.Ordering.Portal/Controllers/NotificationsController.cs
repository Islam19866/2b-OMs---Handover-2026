using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.BusinessLayer.Managers;
using Injaz.Ordering.Context.DatabBases;
using Microsoft.AspNet.Identity;

namespace Injaz.Ordering.Portal.Controllers
{
    public class NotificationsController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: Notifications
        public ActionResult Index()
        {
            return View(db.Notifications.ToList());
        }

        public ActionResult SearchCustomer()
        {

            //if (user.IsFullAccess == true)
            //{
            //    ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole)), "Id", "Name", customer.SalesRepId);
            //}
            //else
            //{

            //    ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole) && i.PartnerId == user.PartnerId), "Id", "Name", customer.SalesRepId);
            //}


            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            ViewBag.ShopTypes = new SelectList(db.CustomerTypes.ToList(), "Id", "Name");
            var salesRepRole = ConfigurationManager.AppSettings["SalesRepRoleId"].ToString();
            if (user.IsFullAccess == true)
            {
                ViewBag.Partners = new SelectList(db.Partners.ToList(), "Code", "Name");
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole)), "Id", "Name");
            }
            else
            {
                ViewBag.Partners = new SelectList(db.Partners.Where(p => p.Code == user.PartnerId), "Code", "Name");
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole) && i.PartnerId == user.PartnerId), "Id", "Name");
            }
            ViewBag.Regionid = new SelectList(db.Regions.ToList(), "Id", "Name");
            ViewBag.AreaId = new SelectList(db.Areas.ToList(), "Id", "Name");
            ViewBag.GovernrateId = new SelectList(db.Governrates.ToList(), "Id", "Name");
            ViewBag.CustomerType = new SelectList(db.CustomerTypes.ToList(), "Id", "Name");
            return View();
        }
        [HttpPost]
        public ActionResult SearchCustomerSubmit(SearchCustomerDto searchCustomerDto)
        {
            searchCustomerDto.UserId = User.Identity.GetUserId();
            var result = CustomerManager.SearchCustomerPortal(searchCustomerDto);
            return PartialView(result.OrderByDescending(c => c.CreatedDate));
        }

        // GET: Notifications/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Notification notification = db.Notifications.Find(id);
            if (notification == null)
            {
                return HttpNotFound();
            }
            return View(notification);
        }

        // GET: Notifications/Create
        public ActionResult Create()
        {
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            ViewBag.ShopTypes = new SelectList(db.CustomerTypes.ToList(), "Id", "Name");
            var salesRepRole = ConfigurationManager.AppSettings["SalesRepRoleId"].ToString();
            if (user.IsFullAccess == true)
            {
                ViewBag.Partners = new SelectList(db.Partners.ToList(), "Code", "Name");
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole)), "Id", "Name");
            }
            else
            {
                ViewBag.Partners = new SelectList(db.Partners.Where(p => p.Code == user.PartnerId), "Code", "Name");
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole) && i.PartnerId == user.PartnerId), "Id", "Name");
            }
            ViewBag.BrandId = new SelectList(db.Brands.ToList(), "Id", "Name");
            ViewBag.CategoryId = new SelectList(db.ItemCategories.ToList(), "Id", "Name");
            ViewBag.Regionid = new SelectList(db.Regions.ToList(), "Id", "Name");
            ViewBag.AreaId = new SelectList(db.Areas.ToList(), "Id", "Name");
            ViewBag.GovernrateId = new SelectList(db.Governrates.ToList(), "Id", "Name");
            ViewBag.CustomerType = new SelectList(db.CustomerTypes.ToList(), "Id", "Name");
            return View();
        
    
    }

        // POST: Notifications/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create( Notification notification , string CustomerCode , int ShopType =0,int Regionid =0, int AreaId =0, int GovernrateId=0)
        {
            if (ModelState.IsValid)
            {

                SearchCustomerDto searchCustomerDto = new SearchCustomerDto();


                if (!string.IsNullOrEmpty( CustomerCode))
                    searchCustomerDto.CustomerCode = CustomerCode;

                if (ShopType !=0)
                     searchCustomerDto.ShopType = ShopType;

                if (Regionid != 0)
                    searchCustomerDto.Regionid = Regionid;

                if (GovernrateId != 0)
                    searchCustomerDto.GovernrateId = GovernrateId;

                if (AreaId != 0)
                    searchCustomerDto.AreaId = AreaId;

                searchCustomerDto.UserId = User.Identity.GetUserId();
                List<int> custList = CustomerManager.SearchCustomerPortal(searchCustomerDto).Select(u=>u.Id).ToList();
      
                notification.Date = DateTime.Now;

                var users = db.AspNetUsers.Where(u => custList.Contains(u.CustomerId.Value)).ToList();
                try
                {

               
                 NotificationManager.SendNotificationAsync(notification, users);
                    return RedirectToAction("Index");

                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("Title", ex.Message);
                    throw;
                }
              
            }

            ViewBag.Regionid = new SelectList(db.Regions.ToList(), "Id", "Name");
            ViewBag.AreaId = new SelectList(db.Areas.ToList(), "Id", "Name");
            ViewBag.GovernrateId = new SelectList(db.Governrates.ToList(), "Id", "Name");
            ViewBag.CustomerType = new SelectList(db.CustomerTypes.ToList(), "Id", "Name");
            ViewBag.BrandId = new SelectList(db.Brands.ToList(), "Id", "Name");
            ViewBag.CategoryId = new SelectList(db.ItemCategories.ToList(), "Id", "Name");
            return View(notification);
        }

        // GET: Notifications/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Notification notification = db.Notifications.Find(id);
            if (notification == null)
            {
                return HttpNotFound();
            }
            return View(notification);
        }

        // POST: Notifications/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,UserId,Title,Message,Date,Ref,Readed,OrderId,MessageAr,TitleAr")] Notification notification)
        {
            if (ModelState.IsValid)
            {
                db.Entry(notification).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(notification);
        }

        // GET: Notifications/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Notification notification = db.Notifications.Find(id);
            if (notification == null)
            {
                return HttpNotFound();
            }
            return View(notification);
        }

        // POST: Notifications/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long id)
        {
            Notification notification = db.Notifications.Find(id);
            db.Notifications.Remove(notification);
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
