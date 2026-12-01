using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Injaz.Ordering.Context.DatabBases;
using Microsoft.AspNet.Identity;
using Injaz.Ordering.Portal.Authorization;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.BusinessLayer.Managers;

namespace Injaz.Ordering.Portal.Controllers
{
    [Auth]
    public class BankDepositsController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: BankDeposits

        public ActionResult Index()
        {
            var imagepath = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();
            ViewBag.imageBaseUrl = imagepath;

            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            if (user.IsFullAccess == true)
            {
                var bankDeposits = db.BankDeposits.Include(b => b.AspNetUser).
               Include(b => b.AspNetUser1).Include(b => b.Partner).Include(b => b.Bank);
                foreach (var item in bankDeposits)
                {
                    item.ReceiptImage = imagepath + item.ReceiptImage;
                }
                return View(bankDeposits.ToList());
            }
            else
            {
                var bankDeposits = db.BankDeposits.Where(d => d.PartnerId == user.PartnerId).Include(b => b.AspNetUser).
               Include(b => b.AspNetUser1).Include(b => b.Partner).Include(b => b.Bank);
                foreach (var item in bankDeposits)
                {
                    item.ReceiptImage = imagepath + item.ReceiptImage;
                }
                return View(bankDeposits.ToList());
            }
               
           
        }
        public ActionResult NotPostedBankDeposits()
        {

            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            var bankDeposits = db.BankDeposits.Where(d => d.PartnerId == user.PartnerId&&( d.IsPosted==false|| d.IsPosted ==null)).Include(b => b.AspNetUser).
                Include(b => b.AspNetUser1).Include(b => b.Partner).Include(b => b.Bank);
            return View(bankDeposits.ToList());
        }

        // GET: BankDeposits/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BankDeposit bankDeposit = db.BankDeposits.Find(id);
            if (bankDeposit == null)
            {
                return HttpNotFound();
            }
            return View(bankDeposit);
        }

        // GET: BankDeposits/Create
        public ActionResult Create()
        {
            ViewBag.BankId = new SelectList(db.Banks, "Id", "Name");
            return View();
        }

        // POST: BankDeposits/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(HttpPostedFileBase file,[Bind(Include = "Id,CreatedBy,CreatedDate,Amount,BankId,Description,IsPosted,PostedBy,PostedDate,PartnerId")] BankDeposit bankDeposit)
        {
            ViewBag.BankId = new SelectList(db.Banks, "Id", "Name");
            if (file != null)
            {
                string extension = System.IO.Path.GetExtension(file.FileName);
                string newFileName = "BankDeposite/"+Guid.NewGuid() + extension;
                string physicalPath = Server.MapPath("~/upload/" + newFileName);
                // save image in folder
                file.SaveAs(physicalPath);
                bankDeposit.ReceiptImage = "/upload/" + newFileName;
            }
            if (ModelState.IsValid)
            {
                var userid = User.Identity.GetUserId();
                var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
                bankDeposit.CreatedBy = User.Identity.GetUserId();
                bankDeposit.CreatedDate = DateTime.Now;
                bankDeposit.IsPosted = false;
                bankDeposit.PartnerId = user.PartnerId;
                db.BankDeposits.Add(bankDeposit);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
 
                return View(bankDeposit);
            }
        }

        // GET: BankDeposits/Edit/5
        public ActionResult Edit(int? id)
        {
            ViewBag.imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BankDeposit bankDeposit = db.BankDeposits.Find(id);
            if(bankDeposit.IsPosted==true)
            {
                return Content("Can't Edit This Bank Deposit Because it was posted");
            }
            if (bankDeposit == null)
            {
                return HttpNotFound();
            }
            ViewBag.BankId = new SelectList(db.Banks, "Id", "Name", bankDeposit.BankId);
            return View(bankDeposit);
        }

        // POST: BankDeposits/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(HttpPostedFileBase file,[Bind(Include = "Id,CreatedBy,CreatedDate,BankId,ReceiptImage,Amount,Description,IsPosted,PostedBy,PostedDate,PartnerId")] BankDeposit bankDeposit)
        {
            ViewBag.imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();

            if (file != null)
            {
                string extension = System.IO.Path.GetExtension(file.FileName);
                string newFileName = "BankDeposite/" + Guid.NewGuid() + extension;
                string physicalPath = Server.MapPath("~/upload/" + newFileName);
                // save image in folder
                file.SaveAs(physicalPath);
                bankDeposit.ReceiptImage = "/upload/" + newFileName;
            }
            if (ModelState.IsValid)
            {
                db.Entry(bankDeposit).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", bankDeposit.CreatedBy);
            ViewBag.PostedBy = new SelectList(db.AspNetUsers, "Id", "Name", bankDeposit.PostedBy);
            ViewBag.PartnerId = new SelectList(db.Partners, "Code", "Name", bankDeposit.PartnerId);
            ViewBag.BankId = new SelectList(db.Banks, "Id", "Name", bankDeposit.BankId);
            return View(bankDeposit);
        }

        // GET: BankDeposits/Delete/5
        //public ActionResult Delete(int? id)
        //{
        //    if (id == null)
        //    {
        //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        //    }
        //    BankDeposit bankDeposit = db.BankDeposits.Find(id);
        //    if (bankDeposit == null)
        //    {
        //        return HttpNotFound();
        //    }
        //    return View(bankDeposit);
        //}

        //// POST: BankDeposits/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public ActionResult DeleteConfirmed(int id)
        //{
        //    BankDeposit bankDeposit = db.BankDeposits.Find(id);
        //    db.BankDeposits.Remove(bankDeposit);
        //    db.SaveChanges();
        //    return RedirectToAction("Index");
        //}
        public ActionResult PostDeposit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BankDeposit bankDeposit = db.BankDeposits.Find(id);
            if (bankDeposit.IsPosted == true)
            {
                return Content("This Bank Deposit Already Posted");
            }
            if (bankDeposit == null)
            {
                return HttpNotFound();
            }
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            bankDeposit.IsPosted = true;
            bankDeposit.PostedBy = User.Identity.GetUserId();
            bankDeposit.PostedDate = DateTime.Now;
            db.SaveChanges();
            ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", bankDeposit.CreatedBy);
            ViewBag.PostedBy = new SelectList(db.AspNetUsers, "Id", "Name", bankDeposit.PostedBy);
            ViewBag.PartnerId = new SelectList(db.Partners, "Code", "Name", bankDeposit.PartnerId);
            return RedirectToAction("NotPostedBankDeposits");
        }

        public ActionResult SearchBankDeposit()
        {
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
           
            if (user.IsFullAccess == true)
            {
                ViewBag.Partners = new SelectList(db.Partners.ToList(), "Code", "Name");
            }
            else
            {
                ViewBag.Partners = new SelectList(db.Partners.Where(p => p.Code == user.PartnerId), "Code", "Name");
            }


            return View();
        }
        [HttpPost]
        public ActionResult SearchBankDepositSubmit(BankDepositDto bankDepositDto)
        {
            var imagepath = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();
            ViewBag.imageBaseUrl = imagepath;

            var result = BankDepositManager.SearchBankDeposit(bankDepositDto);
            foreach (var item in result)
            {
                item.ReceiptImage = imagepath + item.ReceiptImage;
            }
            return PartialView(result);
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
