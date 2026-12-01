using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.BusinessLayer.Managers;
using Injaz.Ordering.BusinessLayer.Utilites;
using Injaz.Ordering.Context.DatabBases;
using Injaz.Ordering.Portal.Authorization;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using Injaz.Ordering.BusinessLayer.Integration;

namespace Injaz.Ordering.Portal.Controllers
{
    [Auth]
    public class SalesOrderController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: ReturnOrder
        public ActionResult ReturnOrderIndex()
        {
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            if (user.IsFullAccess == true)
            {
                var salesOrders = SalesOrderManager.GetSalesOrdersList();
              
                return View(salesOrders.OrderByDescending(s => s.CreatedDate));
                //return View();
            }
            else
            {
                var salesOrders = SalesOrderManager.GetAllSalesOrdersByUserPartner(userid);
                return View(salesOrders);
            }
            //var salesOrders = SalesOrderManager.GetSalesOrders(); GetAllSalesOrdersByUserPartner(User.Identity.GetUserId());

        }
        // GET: SalesOrder
        public ActionResult Index()
        {
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            if(user.IsFullAccess==true)
            {
                var salesOrders = SalesOrderManager.GetSalesOrdersList();
                foreach (var _order in salesOrders)
                {
                    try
                    {
                        if (_order.DeliveryDate == null)
                            _order.DeliveryDate = db.ActionsLogs.FirstOrDefault(o => o.OrderId == _order.Id && o.TargetStatusId == (int)SalesOrderStatusEnum.Delivered).Date;
                    }
                    catch
                    {


                    }

                }
                return View(salesOrders.OrderByDescending(s=>s.CreatedDate));
                //return View();
            }
            else
            {
                var salesOrders = SalesOrderManager.GetAllSalesOrdersByUserPartner(userid);
                foreach (var _order in salesOrders)
                {
                    try
                    {
                        if (_order.DeliveryDate == null)
                            _order.DeliveryDate = db.ActionsLogs.FirstOrDefault(o => o.OrderId == _order.Id && o.TargetStatusId == (int)SalesOrderStatusEnum.Delivered).Date;
                    }
                    catch
                    {


                    }

                }
                return View(salesOrders);
            }
            //var salesOrders = SalesOrderManager.GetSalesOrders(); GetAllSalesOrdersByUserPartner(User.Identity.GetUserId());
          
        }
        public ActionResult Details(int id , string ErrorMessage="")
        {
            //var salesOrders = SalesOrderManager.GetSalesOrdersById(id);
            var userid = User.Identity.GetUserId();
            var salesOrder = SalesOrderManager.GetSalesOrdersDetailsById(id);
            if (salesOrder.DeliveryDate == null)
            {
                
                   var deliverdAction = db.ActionsLogs.FirstOrDefault(o => o.OrderId == salesOrder.Id && o.TargetStatusId == (int)SalesOrderStatusEnum.Delivered);
                if(deliverdAction!=null)
                {
                    salesOrder.DeliveryDate = deliverdAction.Date;
                }
                

            }
            var nextActions = SalesOrderWorkfowManager.GetNextActions(salesOrder.StausId, userid);
            ViewBag.NextActions = nextActions;
            ViewBag.ErrorMessage = ErrorMessage;
            return View(salesOrder);
        }
        public ActionResult ItemDetails(int id)
        {
            var salesOrders = SalesOrderManager.GetSalesOrdersById(id);
            return View(salesOrders);
        }

        public ActionResult ConfirmOrder(int ID)
        {
            //SalesOrderManager.UpdateSalesOrderDiscount(ID);
           // SalesOrderManager.UpdateSalesOrderLineDiscount(ID);
            AddWorkflowActionModel action = new AddWorkflowActionModel()
            {
                ActionId = (int)SalesOrderWorkflowActionEnum.ConfirmOrder,
                UserId = User.Identity.GetUserId(),
                OrderId = ID
            };

            bool isValid = SalesOrderWorkfowManager.ValidateAction(action.OrderId, action.ActionId);


            if (isValid)
            {
                var created = SalesOrderWorkfowManager.AddAction(action);
            }
            //var orderindb = db.SalesOrders.FirstOrDefault(o=>o.Id==ID);
            //var partnerInDb = db.Partners.FirstOrDefault(p => p.Code == orderindb.PartnerId);
            //orderindb.DeliveryDate = DateTime.Now;
            //orderindb.DeliverNumber = ((partnerInDb.PrintDeliverSequence  is null) ? 1 : partnerInDb.PrintDeliverSequence);
            //partnerInDb.PrintDeliverSequence= ((partnerInDb.PrintDeliverSequence is null) ? 1 : partnerInDb.PrintDeliverSequence) + 1;
            //db.SaveChanges();
            return RedirectToAction("Details", "SalesOrder", new { id = ID });
        }
        [HttpGet]
        public ActionResult AssignOrder(int ID)
        {
            var userId = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userId);
          var assignOrderDto = new AssignOrderDto();
            assignOrderDto.OrderID = ID;
            var DeliveryRepRoleId = ConfigurationManager.AppSettings["DeliveryRepRoleId"].ToString();
            if(user.IsFullAccess==true)
            {
                ViewBag.UserId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == DeliveryRepRoleId)), "Id", "Name");
            }
            else
            {
                ViewBag.UserId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == DeliveryRepRoleId) && i.PartnerId == user.PartnerId), "Id", "Name");
            }
           
            return View(assignOrderDto);
        }
        [HttpPost]
        public ActionResult AssignOrder(AssignOrderDto assignOrderDto)
        {
            AddWorkflowActionModel action = new AddWorkflowActionModel()
            {
                ActionId = (int)SalesOrderWorkflowActionEnum.AssignOrder,
                UserId = User.Identity.GetUserId(),
                OrderId = assignOrderDto.OrderID,
                PlannedDeliverydate = assignOrderDto.PlannedDeliverydate
                
            };

            bool isValid = SalesOrderWorkfowManager.ValidateAction(action.OrderId, action.ActionId);


            if (isValid)
            {
                var created = SalesOrderWorkfowManager.AddAction(action);
                if (created)
                {
                    var isAssigned = SalesOrderManager.AssignSalesOrder(assignOrderDto);
                }
            }
            
            

            return RedirectToAction("Details", "SalesOrder", new { id = assignOrderDto.OrderID });
        }
        public ActionResult DeliveryReceive(int ID)
        {
           // SalesOrderManager.UpdateSalesOrderDiscount(ID);
            AddWorkflowActionModel action = new AddWorkflowActionModel()
            {
                ActionId = (int)SalesOrderWorkflowActionEnum.DeliveryReceive,
                UserId = User.Identity.GetUserId(),
                OrderId = ID
            };

            bool isValid = SalesOrderWorkfowManager.ValidateAction(action.OrderId, action.ActionId);


            if (isValid)
            {
                var created = SalesOrderWorkfowManager.AddAction(action);
            }


            return RedirectToAction("Details", "SalesOrder", new { id = ID });
        }

        public ActionResult DeliverOrder(int ID)
        {
            AddWorkflowActionModel action = new AddWorkflowActionModel()
            {
                ActionId = (int)SalesOrderWorkflowActionEnum.DeliverOrder,
                UserId = User.Identity.GetUserId(),
                OrderId = ID
            };

            bool isValid = SalesOrderWorkfowManager.ValidateAction(action.OrderId, action.ActionId);


            if (isValid)
            {
                var created = SalesOrderWorkfowManager.AddAction(action);
            }

            var orderindb = db.SalesOrders.FirstOrDefault(o => o.Id == ID);
            var partnerInDb = db.Partners.FirstOrDefault(p => p.Code == orderindb.PartnerId);
            orderindb.DeliveryDate = DateTime.Now;
            orderindb.DeliverNumber = ((partnerInDb.PrintDeliverSequence is null) ? 1 : partnerInDb.PrintDeliverSequence);
            partnerInDb.PrintDeliverSequence = ((partnerInDb.PrintDeliverSequence is null) ? 1 : partnerInDb.PrintDeliverSequence) + 1;
            db.SaveChanges();
            return RedirectToAction("Details", "SalesOrder", new { id = ID });
        }


        public ActionResult NotDelivered(int ID)
        {
            AddWorkflowActionModel action = new AddWorkflowActionModel()
            {
                ActionId = (int)SalesOrderWorkflowActionEnum.NotDelivered,
                UserId = User.Identity.GetUserId(),
                OrderId = ID
            };

            bool isValid = SalesOrderWorkfowManager.ValidateAction(action.OrderId, action.ActionId);


            if (isValid)
            {
                var created = SalesOrderWorkfowManager.AddAction(action);
            }


            return RedirectToAction("Details", "SalesOrder", new { id = ID });
        }


        public ActionResult CancelOrder(int ID)
        {
            try
            {
                var isCanceled = SalesOrderManager.CancelOrder(ID, User.Identity.GetUserId());
                if (isCanceled)
                {
                    return RedirectToAction("Details", "SalesOrder", new { id = ID });
                }
                else
                {
                    return Content("Order Not returned please try again");
                }
            }
            catch (Exception ex)
            {

                return Content(ex.Message);
            }
            //AddWorkflowActionModel action = new AddWorkflowActionModel()
            //{
            //    ActionId = (int)SalesOrderWorkflowActionEnum.CancelOrder,
            //    UserId = User.Identity.GetUserId(),
            //    OrderId = ID
            //};

            //bool isValid = SalesOrderWorkfowManager.ValidateAction(action.OrderId, action.ActionId);


            //if (isValid)
            //{
            //    var created = SalesOrderWorkfowManager.AddAction(action);
            //}


            //return RedirectToAction("Details", "SalesOrder", new { id = ID });
        }

        public ActionResult ReturnInvoice(int ID)
        {
           bool valid = SalesOrderManager.ReturnInvoice(ID, User.Identity.GetUserId());
            if(valid)
                return RedirectToAction("Details", "SalesOrder", new { id = ID });
            else
                return RedirectToAction("Details", "SalesOrder", new { id = ID, ErrorMessage = "Can't return order" });

        }
        public ActionResult ReturnOrder(int ID)
        {
            try
            {
                var isReturned = SalesOrderManager.ReturnOrder(ID, User.Identity.GetUserId());
                if(isReturned)
                {
                    return RedirectToAction("Details", "SalesOrder", new { id = ID });
                }
               else
                {
                    return Content("Order Not returned please try again");
                }
            }
            catch (Exception ex)
            {

                return Content(ex.Message);
            }

          
        }
        public ActionResult InvoiceOrder(int ID)
        {
            AddWorkflowActionModel action = new AddWorkflowActionModel()
            {
                ActionId = (int)SalesOrderWorkflowActionEnum.InvoiceOrder,
                UserId = User.Identity.GetUserId(),
                OrderId = ID
            };

            bool isValid = SalesOrderWorkfowManager.ValidateAction(action.OrderId, action.ActionId);


            if (isValid)
            {
                var created = SalesOrderWorkfowManager.AddAction(action);
            }
            var orderindb = db.SalesOrders.FirstOrDefault(o => o.Id == ID);
            var partnerInDb = db.Partners.FirstOrDefault(p => p.Code == orderindb.PartnerId);
            orderindb.InvoiceDate = DateTime.Now;
            orderindb.InvoiceNumber = ((partnerInDb.PrintInvoiceSequence is null) ? 1 : partnerInDb.PrintInvoiceSequence);
            partnerInDb.PrintInvoiceSequence = ((partnerInDb.PrintInvoiceSequence is null) ? 1 : partnerInDb.PrintInvoiceSequence) + 1;
 
                    try
                    {

                    db.SaveChanges();
                TargetManager.CalculateCustomerTargetCurrent(orderindb.CustomerId, DateTime.Now); ;
                }
                catch (Exception ex)
                {
                 
                    return RedirectToAction("Details", "SalesOrder", new { id = ID , ErrorMessage=ex.Message });

                }

            
            return RedirectToAction("Details", "SalesOrder", new { id = ID });
        }

        public ActionResult DistributeDiscount(int ID)
        {
            
            var orderindb = db.SalesOrders.FirstOrDefault(o => o.Id == ID);
             
            // Distribute bundle discount 
            orderindb.Total = orderindb.SalesDetials.Where(i => i.ParentItemId == null).Sum(o => (o.Qty * o.Price) - (o.Discount.HasValue ? o.Discount.Value : 0));
            foreach (var bundle in orderindb.SalesDetials.Where(i => i.IsBundleItem))
            {
                var bundlesPrice = bundle.Qty * bundle.Price;
                var childsPrice = orderindb.SalesDetials.Where(i => i.ParentItemId == bundle.ItemId).Sum(o => (o.Qty * o.Price) - (o.Discount.HasValue ? o.Discount.Value : 0));
                var bundleDiscount = childsPrice - bundlesPrice;
                orderindb.Discount = orderindb.Discount.HasValue ? orderindb.Discount.Value : 0 + bundleDiscount;
                orderindb.Charges = 0;
                foreach (var BundleItem in orderindb.SalesDetials.Where(i => i.ParentItemId == bundle.ItemId))
                {

                    if (bundleDiscount > 0)
                    {
                        BundleItem.Discount = BundleItem.Total / childsPrice * (bundleDiscount);

                    }
                }
            }
            try
            {
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                return RedirectToAction("Details", "SalesOrder", new { id = ID, ErrorMessage = ex.Message });
            }


            return RedirectToAction("Details", "SalesOrder", new { id = ID });
        }
        public ActionResult IntegrateOrder(int ID)
        {
            AddWorkflowActionModel action = new AddWorkflowActionModel()
            {
                ActionId = (int)SalesOrderWorkflowActionEnum.IntegrateOrder,
                UserId = User.Identity.GetUserId(),
                OrderId = ID
            };
            var orderindb = db.SalesOrders.FirstOrDefault(o => o.Id == ID & string.IsNullOrEmpty(o.IntegrationNumber));
            if (orderindb !=null)
            {
                
                orderindb.InvoiceDate = DateTime.Now;
                try
                {  
                     var integrated= SalesManger.PostSalesOrderOnERP(User.Identity.GetUserId(), orderindb.Customer.Mobile,orderindb);
                     if(!integrated)
                        return RedirectToAction("Details", "SalesOrder", new { id = ID, ErrorMessage = "Error while integration with ERP , Check log for more details" });

                    var created = SalesOrderWorkfowManager.AddAction(action);
                    db.SaveChanges();
                }
                catch (Exception ex)
                {

                    return RedirectToAction("Details", "SalesOrder", new { id = ID, ErrorMessage = ex.Message });
                }
            }

            return RedirectToAction("Details", "SalesOrder", new { id = ID });
        }
        public ActionResult SearchSalesOrder()
        {
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            ViewBag.Statuses = new SelectList(db.SalesStatuses.ToList(), "Id", "Name");
            var salesRepRole = ConfigurationManager.AppSettings["SalesRepRoleId"].ToString();
            if (user.IsFullAccess == true)
            {
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole)), "Id", "Name");
                ViewBag.Partners = new SelectList(db.Partners.ToList(), "Code", "Name");
            }
            else
            {
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole) && i.PartnerId == user.PartnerId), "Id", "Name");
                ViewBag.Partners = new SelectList(db.Partners.Where(p=>p.Code== user.PartnerId), "Code", "Name");
            }
            ViewBag.Status = new SelectList(db.SalesStatuses.ToList(), "Code", "Name");


            return View();
        }
        [HttpPost]
        public ActionResult SearchSalesOrderSubmit(SearchSalesOrderDto searchSalesOrderDto)
        {
            searchSalesOrderDto.UserId = User.Identity.GetUserId();
            var result = SalesOrderManager.SearchSalesOrderPortal(searchSalesOrderDto);
            return PartialView(result);
        }
        public ActionResult PrintDeliver(int id)
        {
            var order = db.SalesOrders.Include(o=>o.Customer).FirstOrDefault(o => o.Id == id);
            return View(order);
        }
        public ActionResult PrintInvoice(int id)
        {
            var order = db.SalesOrders.FirstOrDefault(o => o.Id == id);
            return View(order);
        }

        public ActionResult TemplateSalesOrder()
        {
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            //ViewBag.Statuses = new SelectList(db.SalesStatuses.ToList(), "Id", "Name");
            var salesRepRole = ConfigurationManager.AppSettings["SalesRepRoleId"].ToString();
            if (user.IsFullAccess == true)
            {
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole)), "Id", "Name");
               // ViewBag.Partners = new SelectList(db.Partners.ToList(), "Code", "Name");
            }
            else
            {
                ViewBag.SalesRepId = new SelectList(db.AspNetUsers.Where(i => i.AspNetRoles.Any(p => p.Id == salesRepRole) && i.PartnerId == user.PartnerId), "Id", "Name");
               // ViewBag.Partners = new SelectList(db.Partners.Where(p => p.Code == user.PartnerId), "Code", "Name");
            }
            ViewBag.Brandid = new SelectList(db.Brands.ToList(), "Id", "Name");
            ViewBag.StatusId = new SelectList(db.SalesStatuses.ToList(), "Id", "Name");

            return View();
        }
        [HttpPost]
        public ActionResult TemplateSalesOrderSubmit(TemplateSalesOrderDto templateSalesOrderDto)
        {
            var result = SalesOrderManager.TemplateSearchSalesOrderPortal(templateSalesOrderDto);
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