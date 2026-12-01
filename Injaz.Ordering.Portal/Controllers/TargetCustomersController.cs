using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Injaz.Ordering.BusinessLayer.Managers;
using Injaz.Ordering.Context.DatabBases;
using Microsoft.AspNet.Identity;

namespace Injaz.Ordering.Portal.Controllers
{
    public class TargetCustomersController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: TargetCustomers
        public ActionResult Index(int GroupId=0)
        {
            if (GroupId > 0)
            {
                ViewBag.GroupId = new SelectList(TargetManager.GetTargetGroups(), "Id", "Name",GroupId);
                var targetCustomers = db.TargetCustomers.Where(t => t.GroupId == GroupId).Include(t => t.AspNetUser).Include(t => t.Customer).Include(t => t.TargetType1);
                return View(targetCustomers.ToList());
            }
            else
            {
                ViewBag.GroupId = new SelectList(TargetManager.GetTargetGroups(), "Id", "Name");

                return View(new List<TargetCustomer>());
            }
 
        }

        // GET: TargetCustomers/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TargetCustomer targetCustomer = db.TargetCustomers.Find(id);
            if (targetCustomer == null)
            {
                return HttpNotFound();
            }
            return View(targetCustomer);
        }

        // GET: TargetCustomers/Create
        public ActionResult Create()
        {
           
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "ShopName");
            ViewBag.GroupId = new SelectList(TargetManager.GetTargetGroups(), "Id", "Name");

            return View();
        }

        // POST: TargetCustomers/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,CustomerId,TargetYear,TargetMonth,ItemScope,ItemValue,RequiredValue,AcheivedValue,CreatedDate,CreatedBy,ModifiedDate,ModifiedBy,TargetType,IsClosed,ClosedDate")] TargetCustomer targetCustomer)
        {
            if (ModelState.IsValid)
            {
                targetCustomer.CreatedBy = User.Identity.GetUserId();
                targetCustomer.CreatedDate = DateTime.Now;
                targetCustomer.TargetType = 1; // Value
                db.TargetCustomers.Add(targetCustomer);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            
            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "ShopName", targetCustomer.CustomerId);
           // ViewBag.TargetType = new SelectList(db.TargetTypes, "Id", "Name", targetCustomer.TargetType);
            ViewBag.GroupId = new SelectList(db.TargetGroups.Where(t => !t.Closed), "Id", "Name");

            return View(targetCustomer);
        }

        public ActionResult Calculate()
        {
            ViewBag.GroupId = new SelectList(db.TargetGroups.Where(t => !t.Closed), "Id", "Name");

            ViewBag.CustomerId = new SelectList(db.Customers, "Id", "ShopName");

            return View();
        }

        // POST: TargetCustomers/Calculate
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Calculate([Bind(Include = "Id,CustomerId,TargetYear,TargetMonth")] TargetCustomer targetCustomer)
        {
            try
            {

            
            TargetManager.UpdateCustomerTargetValue(targetCustomer.CustomerId, targetCustomer.TargetGroup.Month, targetCustomer.TargetGroup.Year);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.CustomerId = new SelectList(db.Customers, "Id", "ShopName", targetCustomer.CustomerId);
                ViewBag.TargetType = new SelectList(db.TargetTypes, "Id", "Name", targetCustomer.TargetType);

                return View(targetCustomer);
            }
           
           
        }

        public ActionResult ImportExcel()
        {
            ViewBag.GroupId = new SelectList(TargetManager.GetTargetGroups(), "Id", "Name");

            return View();
        }
        [ActionName("Importexcel")]
        [HttpPost]
        public ActionResult Importexcel1(int GroupId)
        {

            try
            {
                if (Request.Files["FileUpload1"].ContentLength > 0)
                {
                    string extension = System.IO.Path.GetExtension(Request.Files["FileUpload1"].FileName).ToLower();
                    string query = null;
                    string connString = "";




                    string[] validFileTypes = { ".xls", ".xlsx", ".csv" };

                    string path1 = string.Format("{0}/{1}", Server.MapPath("~/Content/Uploads"), Request.Files["FileUpload1"].FileName);
                    if (!Directory.Exists(path1))
                    {
                        Directory.CreateDirectory(Server.MapPath("~/Content/Uploads"));
                    }
                    if (validFileTypes.Contains(extension))
                    {
                        if (System.IO.File.Exists(path1))
                        { System.IO.File.Delete(path1); }
                        Request.Files["FileUpload1"].SaveAs(path1);
                        if (extension == ".csv")
                        {
                            DataTable dt = BusinessLayer.Utilites.ImportExcel.ConvertCSVtoDataTable(path1);
                            ViewBag.Data = dt;
                            var isInserted = TargetManager.ImportCustomerTarget(GroupId,dt, User.Identity.GetUserId());
                            if (isInserted != "Success")
                            {
                                ViewBag.Data = null;
                                ViewBag.Error = isInserted;
                                return View();
                            }
                        }
                        //Connection String to Excel Workbook  
                        else if (extension.Trim() == ".xls")
                        {
                            connString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + path1 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                            DataTable dt = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ConvertXSLXtoDataTable(path1, connString);
                            ViewBag.Data = dt;
                            var isInserted = TargetManager.ImportCustomerTarget(GroupId, dt, User.Identity.GetUserId());
                            if (isInserted != "Success")
                            {
                                ViewBag.Data = null;
                                ViewBag.Error = isInserted;
                                return View();
                            }
                        }
                        else if (extension.Trim() == ".xlsx")
                        {
                            connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path1 + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                            DataTable dt = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ConvertXSLXtoDataTable(path1, connString);
                            ViewBag.Data = dt;
                            var isInserted = Injaz.Ordering.BusinessLayer.Managers.TargetManager.ImportCustomerTarget(GroupId,dt, User.Identity.GetUserId());
                            if (isInserted != "Success")
                            {
                                ViewBag.Data = null;
                                ViewBag.Error = isInserted;
                                return View();
                            }
                        }

                    }
                    else
                    {
                        ViewBag.Error = "Please Upload Files in .xls, .xlsx or .csv format";

                    }

                }
                ViewBag.GroupId = new SelectList(TargetManager.GetTargetGroups(), "Id", "Name",GroupId);

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.GroupId = new SelectList(TargetManager.GetTargetGroups(), "Id", "Name",GroupId);

                ViewBag.Error = ex.Message;
                return View();
            }

        }
        // GET: TargetCustomers/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TargetCustomer targetCustomer = db.TargetCustomers.Find(id);
            if (targetCustomer == null)
            {
                return HttpNotFound();
            }
            return View(targetCustomer);
        }

        // POST: TargetCustomers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long id)
        {
            TargetCustomer targetCustomer = db.TargetCustomers.Find(id);
            db.TargetCustomers.Remove(targetCustomer);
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
