using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Injaz.Ordering.Context.DatabBases;
using Injaz.Ordering.Portal.Authorization;
using Microsoft.AspNet.Identity;
using Injaz.Ordering.BusinessLayer.Managers;

namespace Injaz.Ordering.Portal.Controllers
{
    public class ItemDiscountsController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: ItemDiscounts
        [Auth]
        public ActionResult Index()
        {
            var itemDiscounts = db.ItemDiscounts.Include(i => i.Item);
            return View(itemDiscounts.ToList());
        }

        // GET: ItemDiscounts/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ItemDiscount itemDiscount = db.ItemDiscounts.Find(id);
            if (itemDiscount == null)
            {
                return HttpNotFound();
            }
            return View(itemDiscount);
        }

        // GET: ItemDiscounts/Create
        public ActionResult Create()
        {
            ViewBag.ItemId = new SelectList(db.Items, "Code", "Name");
            ViewBag.DiscountTypeId = new SelectList(db.DiscountTypes.Where(d => d.IsActive), "Id", "Name");

            return View();
        }


        //public string CheckDiscount( int Id)
        //{
        //  var discount=   ItemDiscountManager.GetItemDiscount("SDCZ50-016G-B35",Id);
        //    return discount.ToString();
        //}
        // POST: ItemDiscounts/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,ItemId,QtyFrom,QtyTo,DiscountTypeId,DiscountValue,DateFrom,DateTo")] ItemDiscount itemDiscount)
        {
            itemDiscount.CreatedBy = User.Identity.GetUserId();
            itemDiscount.CreatedDate = DateTime.Now;
            if (validateDiscount(itemDiscount))
            {
                if (ModelState.IsValid)
                    {
               
                    db.ItemDiscounts.Add(itemDiscount);
                    db.SaveChanges();
                    return RedirectToAction("Index");

                     }
            }
            else
            {
                ModelState.AddModelError("QtyFrom", "Can't add discount for same range");
            }


            ViewBag.ItemId = new SelectList(db.Items, "Code", "Name", itemDiscount.ItemId);
            ViewBag.DiscountTypeId = new SelectList(db.DiscountTypes.Where(d => d.IsActive), "Id", "Name");
            return View(itemDiscount);
        }

        private bool validateDiscount(ItemDiscount itemDiscount)
        {
            int count = db.ItemDiscounts.Where(i => i.ItemId == itemDiscount.ItemId
                                    && itemDiscount.QtyFrom >= i.QtyFrom
                                    & itemDiscount.QtyFrom <= i.QtyTo
                                    ).Count();
            count =count+ db.ItemDiscounts.Where(i => i.ItemId == itemDiscount.ItemId
                                    && itemDiscount.QtyTo >= i.QtyFrom
                                    & itemDiscount.QtyTo <= i.QtyTo
                                    ).Count();
            if (count > 0)
                return false;
            else
                return true;
        }

        // GET: ItemDiscounts/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ItemDiscount itemDiscount = db.ItemDiscounts.Find(id);
            if (itemDiscount == null)
            {
                return HttpNotFound();
            }
            ViewBag.ItemId = new SelectList(db.Items, "Code", "Name", itemDiscount.ItemId);
            return View(itemDiscount);
        }

        // POST: ItemDiscounts/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,ItemId,QtyFrom,QtyTo,DiscountTypeId,DiscountValue,DateFrom,DateTo,CreatedBy,CreatedDate,ModifiedBy,ModifiedDate")] ItemDiscount itemDiscount)
        {
            if (validateDiscount(itemDiscount))
            {
                if (ModelState.IsValid)
                {
                
                    db.Entry(itemDiscount).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                
              else
                {
                    ModelState.AddModelError("QtyFrom", "Can't add discount for same range");
                }
            }
            ViewBag.ItemId = new SelectList(db.Items, "Code", "Name", itemDiscount.ItemId);
            return View(itemDiscount);
        }

        // GET: ItemDiscounts/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ItemDiscount itemDiscount = db.ItemDiscounts.Find(id);
            if (itemDiscount == null)
            {
                return HttpNotFound();
            }
            return View(itemDiscount);
        }

        // POST: ItemDiscounts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            ItemDiscount itemDiscount = db.ItemDiscounts.Find(id);
            db.ItemDiscounts.Remove(itemDiscount);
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
