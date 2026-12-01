using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Injaz.Ordering.Context.DatabBases;
using Microsoft.AspNet.Identity;
using System.Configuration;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.Portal.Authorization;
using Injaz.Ordering.BusinessLayer.Managers;
using Injaz.Ordering.Portal.Models;
using Injaz.Ordering.BusinessLayer.Integration;
using Newtonsoft.Json.Linq;

namespace Injaz.Ordering.Portal.Controllers
{
    [Auth]
    public class CustomersController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: Customers
        public ActionResult Index()
        {
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            if(user.IsFullAccess==true)
            {
                var customers = db.Customers.Where(c=>c.IsConfirmed==false|| c.IsConfirmed == null).
               Include(c => c.Area).
               Include(c => c.AspNetUser).Include(c => c.AspNetUser1).
               Include(c => c.AspNetUser2).Include(c => c.CustomerType).Include(c => c.Region).
               Include(c => c.Partner).Include(c => c.Area).Include(c => c.Governrate);
                return View(customers.OrderByDescending(c=>c.CreatedDate).ToList());
            }
            else
            {
                var customers = db.Customers.Where(cust => cust.PartnerId == user.PartnerId &&(cust.IsConfirmed == false || cust.IsConfirmed == null)).
               Include(c => c.Area).
               Include(c => c.AspNetUser).Include(c => c.AspNetUser1).
               Include(c => c.AspNetUser2).Include(c => c.CustomerType).Include(c => c.Region).
               Include(c => c.Partner).Include(c => c.Area).Include(c => c.Governrate);
                return View(customers.ToList());
            }
           
        }

        // GET: Customers/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }

            if (ConfigurationManager.AppSettings["CustomerImageBaseUrl"] != null)
            {
                string imageBaseUrl = ConfigurationManager.AppSettings["CustomerImageBaseUrl"].ToString();
                customer.ComAttachmentPath = imageBaseUrl + customer.ComAttachmentPath;
                customer.PersonalIdAttachmentPath = imageBaseUrl + customer.PersonalIdAttachmentPath;
                customer.ShopAttachmentPath = imageBaseUrl + customer.ShopAttachmentPath;
                customer.TaxAttachmentPath = imageBaseUrl + customer.TaxAttachmentPath;

            }
            return View(customer);
        }

        // GET: Customers/Create
        public ActionResult Create()
        {
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            var salesRepRole = ConfigurationManager.AppSettings["SalesRepRoleId"].ToString();
            if (user.IsFullAccess == true)
            {
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole)), "Id", "Name");
            }
            else
            {
              
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole) && i.PartnerId == user.PartnerId), "Id", "Name");
            }
              
           
            ViewBag.AreaId = new SelectList(db.Areas, "Id", "Name");
            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name");
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name");

            ViewBag.CustomerTypeId = new SelectList(db.CustomerTypes, "Id", "Name");
            ViewBag.PartnerId = new SelectList(db.Partners, "Code", "Name");
            ViewBag.GovernrateId = new SelectList(db.Governrates, "Id", "Name");
            ViewBag.RegionId = new SelectList(db.Regions, "Id", "Name");
            return View();
        }

        // POST: Customers/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Code,ShopName,OwnerName,Mobile,Location,PartnerId,CreatedDate,CreatedBy,Address,LastModified,ModifiedBy,IsConfirmed,IsActive,SalesRepId,AreaId,RegionId,CustomerTypeId,NationalId,GovernrateId")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                customer.Code = "Not Integrated";
                customer.CreatedBy = User.Identity.GetUserId();
                customer.CreatedDate = DateTime.Now;
                db.Customers.Add(customer);
                db.SaveChanges();
                customer.Code = "C-" + customer.Id;
                db.SaveChanges();
                return RedirectToAction("Details", new { id = customer.Id });
            }

            ViewBag.AreaId = new SelectList(db.Areas, "Id", "Name", customer.AreaId);
            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", customer.CreatedBy);
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name", customer.ModifiedBy);
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            var salesRepRole = ConfigurationManager.AppSettings["SalesRepRoleId"].ToString();
            if (user.IsFullAccess == true)
            {
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole)), "Id", "Name");
            }
            else
            {

                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole) && i.PartnerId == user.PartnerId), "Id", "Name");
            }

            ViewBag.CustomerTypeId = new SelectList(db.CustomerTypes, "Id", "Name", customer.CustomerTypeId);
            ViewBag.PartnerId = new SelectList(db.Partners, "Code", "Name", customer.PartnerId);
            ViewBag.GovernrateId = new SelectList(db.Governrates, "Id", "Name",customer.GovernrateId);
            ViewBag.RegionId = new SelectList(db.Regions, "Id", "Name", customer.RegionId);
            return View(customer);
        }

        // GET: Customers/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            ViewBag.AreaId = new SelectList(db.Areas, "Id", "Name", customer.AreaId);
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            var salesRepRole = ConfigurationManager.AppSettings["SalesRepRoleId"].ToString();
            if (user.IsFullAccess == true)
            {
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole)), "Id", "Name",customer.SalesRepId);
            }
            else
            {

                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole) && i.PartnerId == user.PartnerId), "Id", "Name", customer.SalesRepId);
            }
            ViewBag.CustomerTypeId = new SelectList(db.CustomerTypes, "Id", "Name", customer.CustomerTypeId);
            ViewBag.PartnerId = new SelectList(db.Partners, "Code", "Name", customer.PartnerId);
            ViewBag.GovernrateId = new SelectList(db.Governrates, "Id", "Name", customer.GovernrateId);
            ViewBag.RegionId = new SelectList(db.Regions, "Id", "Name", customer.RegionId);
            return View(customer);
        }

        // POST: Customers/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Customer customer)
        {
            if (ModelState.IsValid)
            {
                db.Entry(customer).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Details", new { id = customer.Id });
            }
            ViewBag.AreaId = new SelectList(db.Areas, "Id", "Name", customer.AreaId);
            //ViewBag.CreatedBy = new SelectList(db.AspNetUsers, "Id", "Name", customer.CreatedBy);
            //ViewBag.ModifiedBy = new SelectList(db.AspNetUsers, "Id", "Name", customer.ModifiedBy);
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            var salesRepRole = ConfigurationManager.AppSettings["SalesRepRoleId"].ToString();
            if (user.IsFullAccess == true)
            {
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole)), "Id", "Name", customer.SalesRepId);
            }
            else
            {

                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole) && i.PartnerId == user.PartnerId), "Id", "Name", customer.SalesRepId);
            }

           
            ViewBag.CustomerTypeId = new SelectList(db.CustomerTypes, "Id", "Name", customer.CustomerTypeId);
            ViewBag.PartnerId = new SelectList(db.Partners, "Code", "Name", customer.PartnerId);
            ViewBag.GovernrateId = new SelectList(db.Governrates, "Id", "Name", customer.GovernrateId);
            ViewBag.RegionId = new SelectList(db.Regions, "Id", "Name", customer.RegionId);

            return View(customer);
        }


        // GET: Customers/Details/5
        public ActionResult GetCustomerDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);

            if (customer == null)
            {
                return HttpNotFound();
            }
            return PartialView("_CustomerDetails", customer);
        }
        // GET: Customers/Delete/5
        //public ActionResult Delete(int? id)
        //{
        //    if (id == null)
        //    {
        //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        //    }
        //    Customer customer = db.Customers.Find(id);
        //    if (customer == null)
        //    {
        //        return HttpNotFound();
        //    }
        //    return View(customer);
        //}

        //// POST: Customers/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public ActionResult DeleteConfirmed(int id)
        //{
        //    Customer customer = db.Customers.Find(id);
        //    db.Customers.Remove(customer);
        //    db.SaveChanges();
        //    return RedirectToAction("Index");
        //}

        [HttpPost]
        public ActionResult GetRegionGov(string regionID)
        {
            int _regionID;
            List<SelectListItem> regionGovs = new List<SelectListItem>();
            if (!string.IsNullOrEmpty(regionID))
            {
                _regionID = Convert.ToInt32(regionID);
                List<Governrate> districtslist = db.Governrates.Where(x => x.RegionId == _regionID ).ToList();
                districtslist.ForEach(x =>
                {
                    regionGovs.Add(new SelectListItem { Text = x.Name, Value = x.Id.ToString() });
                });
            }
            return Json(regionGovs, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetGovArea(string govid)
        {
            int _govid;
            List<SelectListItem> govAreas = new List<SelectListItem>();
            if (!string.IsNullOrEmpty(govid))
            {
                _govid = Convert.ToInt32(govid);
                List<Area> districtslist = db.Areas.Where(x => x.GovernrateId == _govid).ToList();
                districtslist.ForEach(x =>
                {
                    govAreas.Add(new SelectListItem { Text = x.Name, Value = x.Id.ToString() });
                });
            }
            return Json(govAreas, JsonRequestBehavior.AllowGet);
        }


        public ActionResult CustomersLocations()
        {
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            var salesRepRole = ConfigurationManager.AppSettings["SalesRepRoleId"].ToString();
            if (user.IsFullAccess == true)
            {
                ViewBag.Partnerid = new SelectList(db.Partners.ToList(), "Code", "Name");
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole)), "Id", "Name");
                ViewBag.CustomerId = new SelectList(db.Customers, "Id", "ShopName");
            }
            else
            {
                ViewBag.Partnerid = new SelectList(db.Partners.Where(p => p.Code == user.PartnerId), "Code", "Name");
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole) && i.PartnerId == user.PartnerId), "Id", "Name");
                ViewBag.CustomerId = new SelectList(db.Customers.Where(c=>c.PartnerId== user.PartnerId), "Id", "ShopName");
            }
            
           
            return View();
        }



        public JsonResult GetCustomerLocations(string Custid,string Partnerid, string SalesRepId)
        {
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            IQueryable<Customer> query = db.Set<Customer>();
            
            query = query.Where(ct => ct.Location != null );

          
            if (!string.IsNullOrEmpty(Custid))
            {
                var id = Convert.ToInt32(Custid);
                query = query.Where(ct => ct.Id == id);
            }
               

            if (!string.IsNullOrEmpty(Partnerid))
                query = query.Where(ct => ct.PartnerId == Partnerid);

            if (!string.IsNullOrEmpty(SalesRepId))
                query = query.Where(ct => ct.SalesRepId == SalesRepId);

            if (user.IsFullAccess==true)
            {
                
                var cust = query.ToList();

                List<CustGeoLocation> custGeoLocations = new List<CustGeoLocation>();
                foreach (var item in cust)
                {
                    var cGeoLocation = new CustGeoLocation();
                    List<string> geolocation = item.Location.Split(',').ToList<string>();
                    cGeoLocation.Name = item.ShopName;
                    cGeoLocation.Code = item.Code;
                    cGeoLocation.Address = item.Address;
                    cGeoLocation.Latitude = geolocation[0];
                    cGeoLocation.Longitude = geolocation[1];
                    custGeoLocations.Add(cGeoLocation);

                }
                return Json(custGeoLocations, JsonRequestBehavior.AllowGet);

            }
            else
            {
                query = query.Where(cu=>cu.PartnerId==user.PartnerId);
                var cust = query.ToList();
                List<CustGeoLocation> custGeoLocations = new List<CustGeoLocation>();
                foreach (var item in cust)
                {
                    List<string> geolocation = item.Location.Split(',').ToList<string>();
                    var cGeoLocation = new CustGeoLocation();
                    cGeoLocation.Name = item.ShopName;
                    cGeoLocation.Code = item.Code;
                    cGeoLocation.Address = item.Address;
                    cGeoLocation.Latitude = geolocation[0];
                    cGeoLocation.Longitude = geolocation[1];

                    custGeoLocations.Add(cGeoLocation);

                }
                return Json(custGeoLocations, JsonRequestBehavior.AllowGet);
               
            }


           
          
          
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
            return PartialView(result.OrderByDescending(c=>c.CreatedDate));
        }
       
        public ActionResult Confirm(int? id , string errorMessage="")
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            var salesRepRole = ConfigurationManager.AppSettings["SalesRepRoleId"].ToString();
            if (user.IsFullAccess == true)
            {
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole)), "Id", "Name");
            }
            else
            {

                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole) && i.PartnerId == user.PartnerId), "Id", "Name");
            }

            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            if (ConfigurationManager.AppSettings["CustomerImageBaseUrl"] != null)
            {
                string imageBaseUrl = ConfigurationManager.AppSettings["CustomerImageBaseUrl"].ToString();
                customer.ComAttachmentPath = imageBaseUrl + customer.ComAttachmentPath;
                customer.PersonalIdAttachmentPath = imageBaseUrl + customer.PersonalIdAttachmentPath;
                customer.ShopAttachmentPath = imageBaseUrl + customer.ShopAttachmentPath;
                customer.TaxAttachmentPath = imageBaseUrl + customer.TaxAttachmentPath;

            }
            ViewBag.ErrorMessage = errorMessage;
            return View(customer);

        }
        

        [HttpPost]
        public ActionResult Confirm( string SalesRepId, int Id)
        {

            Customer customer = db.Customers.Find(Id);
            try
            {
                string customerCode = "C" + Id.ToString();
                if (string.IsNullOrEmpty(customer.ExternalId))
                {
                    IntegratoionManager.AddERPClient(customer, User.Identity.GetUserId());
                    CustomerManager.UpdateCustomerIntegrationFlag(Id, 1);
                    customer.ExternalId = "1";
                }
                if (customer.ExternalId == "1")
                {
                    IntegratoionManager.AddERPCustomer(customer, User.Identity.GetUserId());
                    CustomerManager.UpdateCustomerIntegrationFlag(Id, 2);
                }
                CustomerManager.ConfirmCustomer(customerCode,SalesRepId,Id);
                ViewBag.ErrorMessage = "Confirmed Successfully";
                return RedirectToAction("Details", new { id = customer.Id});

                // return View("Details", customer);
                // return String.Format("Customer {0} Confirmed Successfully",customer.OwnerName);
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var error = ex.EntityValidationErrors.FirstOrDefault().ValidationErrors.FirstOrDefault();

                ExceptionLoManager.LogException(ex.Message, "ConfirmCustomer", error.PropertyName + " : " + error.ErrorMessage);
                ViewBag.ErrorMessage = ex.Message;
                return RedirectToAction("Confirm", new { id = customer.Id, errorMessage = ex.Message });

            }
            catch (Exception ex)
            {
                // Assuming jsonResponse contains your JSON response
                //string jsonResponse = ex.Message;
                //int startIndex = jsonResponse.IndexOf("exceptionMessage");
                //int endIndex = jsonResponse.IndexOf("exceptionType");
                //string exceptionMessage = jsonResponse.Substring(startIndex,endIndex-startIndex);

                ViewBag.ErrorMessage = "Error while confirming customer " + ex.Message+ "Check Log";
                ExceptionLoManager.LogException(ex.Message, "ConfirmCustomer", ex.Message);

                //return View("_Details", customer);
                // return String.Format("Customer {0} not confirmed , please check log for more details", customer.OwnerName);

                return RedirectToAction("Confirm", new { id = customer.Id , errorMessage=ex.Message });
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
