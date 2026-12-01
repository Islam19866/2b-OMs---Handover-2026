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
using Microsoft.Ajax.Utilities;

namespace Injaz.Ordering.Portal.Controllers
{
    [Auth]
    public class BundelItemsController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: BundelItems
        public ActionResult Index(string code)
        {
            var bundelItems = db.BundelItems.Where(i => i.BundleCode == code).Include(b => b.Item).Include(b => b.Item1);
            ViewBag.code = code;
            try
            {
                var bundle = db.Items.FirstOrDefault(b => b.Code == code);
                ViewBag.Bundle = bundle.Code + " / " + bundle.Name;
            }
            catch 
            {

                ViewBag.Bundle = ".....";
            }
           
            return View(bundelItems.ToList());
        }
        //public ActionResult BundelItems(string code)
        //{
        //    var bundelItems = db.BundelItems.Where(i=>i.BundleCode==code).Include(b => b.Item).Include(b => b.Item1);
        //    return View(bundelItems.ToList());
        //}

        // GET: BundelItems/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BundelItem bundelItem = db.BundelItems.Find(id);
            if (bundelItem == null)
            {
                return HttpNotFound();
            }
            return View(bundelItem);
        }

        // GET: BundelItems/Create
        public ActionResult Create(string code)
        {
            var bundle = db.Items.FirstOrDefault(b => b.Code == code);

            ViewBag.ItemCode = new SelectList(db.Items.Where(i=>i.IsBundle==false & i.IsActive ), "Code", "Name");
            ViewBag.BundleCode = bundle.Code;
            ViewBag.Bundle = bundle.Code+"--"+bundle.Name;

            return View();
        }

        // POST: BundelItems/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(string BundleCode,string ItemCode, int Qty)
        {
            BundelItem bundelItem = new BundelItem();
            bundelItem.BundleCode = BundleCode;
            bundelItem.Qty = Qty;
            bundelItem.ItemCode = ItemCode;
            bundelItem.ModelCode = ItemCode;
            db.BundelItems.Add(bundelItem);
                db.SaveChanges();
                return RedirectToAction("Index",new {code= bundelItem.BundleCode });
            
        }

        // GET: BundelItems/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BundelItem bundelItem = db.BundelItems.Find(id);
            if (bundelItem == null)
            {
                return HttpNotFound();
            }
            //ViewBag.BundleCode = new SelectList(db.Items, "Code", "Name", bundelItem.BundleCode);
            ViewBag.ItemCode = new SelectList(db.Items.Where(i => i.IsBundle == false), "Code", "Name", bundelItem.ItemCode);
            var items = db.Items.Where(i => i.IsBundle == false && i.Model != null && i.Model != "")
               .OrderBy(m => m.Model)
                  .Select(i => i.Model)
                  .Distinct();
            ViewBag.ModelCode = new SelectList(items, bundelItem.ModelCode);
            try
            {
                var bundle = db.Items.FirstOrDefault(b => b.Code == bundelItem.BundleCode);
                ViewBag.Bundle = bundle.Code + " / " + bundle.Name;
            }
            catch
            {

                ViewBag.Bundle = ".....";
            }
            //ViewBag.ModelCode = new SelectList(db.ItemModels, "Code", "Name", bundelItem.ModelCode);
            return View(bundelItem);
        }

        // POST: BundelItems/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,BundleCode,ItemCode,Qty,Description,ModelCode")] BundelItem bundelItem)
        {
            if (ModelState.IsValid)
            {
                //if (bundelItem.ItemCode == null && bundelItem.ModelCode == null)
                //{
                //    return Content("Select at least item or Model ");
                //}
                //if (bundelItem.ItemCode != null && bundelItem.ModelCode != null)
                //{
                //    return Content("You must Select  item or Model ");
                //}
                db.Entry(bundelItem).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index", new { code = bundelItem.BundleCode });
            }
            //ViewBag.BundleCode = new SelectList(db.Items, "Code", "Name", bundelItem.BundleCode);
            ViewBag.ItemCode = new SelectList(db.Items.Where(i => i.IsBundle == false), "Code", "Name", bundelItem.ItemCode);
            //ViewBag.ModelCode = new SelectList(db.ItemModels, "Code", "Name", bundelItem.ModelCode);
            var items = db.Items.Where(i => i.IsBundle == false && i.Model != null && i.Model != "")
                 .OrderBy(m => m.Model)
                  .Select(i => i.Model)
                  .Distinct();
            ViewBag.ModelCode = new SelectList(items, bundelItem.ModelCode);
            return View(bundelItem);
        }

        // GET: BundelItems/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BundelItem bundelItem = db.BundelItems.Find(id);
            if (bundelItem == null)
            {
                return HttpNotFound();
            }
            return View(bundelItem);
        }

        // POST: BundelItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            BundelItem bundelItem = db.BundelItems.Find(id);
            var code = bundelItem.BundleCode;
            db.BundelItems.Remove(bundelItem);
            db.SaveChanges();
            return RedirectToAction("Index", new { code = code });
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
