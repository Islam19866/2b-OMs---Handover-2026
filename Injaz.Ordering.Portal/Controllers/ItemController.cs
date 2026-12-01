using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.BusinessLayer.Integration;
using Injaz.Ordering.BusinessLayer.Managers;
using Injaz.Ordering.Context.DatabBases;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Injaz.Ordering.Portal.Controllers
{
    public class ItemController : BaseController

    {
        // GET: Item
        public ActionResult Index()
        {
            var items = ItemManager.GetAllItems();
            return View(items);
        }
        public ActionResult ItemDetails(string code)
        {
            var item = ItemManager.GetItemDetailsForView(code);
            string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();
            foreach (var itemimg in item.ItemImages)
            {
               
                    itemimg.ImagePath = imageBaseUrl + itemimg.ImagePath;
                

            }
            return View(item);
        }
        public ActionResult PreviewImage(int id)
        {
            string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();
            var item = ItemManager.GetImageUrl(id);
           
            string url = imageBaseUrl+item;
          
            return Redirect(url);
        }

        public ActionResult DeleteImage(int id)
        {
            var item = ItemManager.DeleteImage(id);
            return RedirectToAction("ItemDetails", new { code = item });
            
        }

        public ActionResult IntegrateItem(string ItemCode)
        {
            var item = IntegratoionManager.IntegrateItemsBySKU(User.Identity.GetUserId(), ItemCode);
            return RedirectToAction("ItemDetails", new { code = ItemCode });

        }
        public ActionResult AddImage(string id)
        {
            ViewBag.id = id;
            var itemImage = new ItemImage();
            return PartialView(itemImage);

        }
        [HttpPost]
        public ActionResult AddImage(HttpPostedFileBase file,ItemImage itemImage, string id)
        {

            if (file != null)
            {
                using (SFAEntities ctx = new SFAEntities())
                {
                    

                    string extension = System.IO.Path.GetExtension(file.FileName);
                    string newFileName = Guid.NewGuid() + extension;
                    string physicalPath = Server.MapPath("~/upload/" + newFileName);
                    // save image in folder
                    file.SaveAs(physicalPath);

                    //string host = HttpContext.Request.Url.Authority;
                  
                    itemImage.ImagePath ="/upload/" + newFileName;
                    itemImage.CreatedBy= User.Identity.GetUserId();
                    itemImage.CreatedDate = DateTime.Now;
                    itemImage.ItemCode = id;
                    itemImage.IsActive = true;
                    ctx.ItemImages.Add(itemImage);
                    ctx.SaveChanges();
                }
                  

            }
            if (itemImage.ImagePath != null)
            {
                using (SFAEntities ctx = new SFAEntities())
                { 
                    itemImage.CreatedBy = User.Identity.GetUserId();
                    itemImage.CreatedDate = DateTime.Now;
                    itemImage.ItemCode = id;
                    itemImage.IsActive = true;
                    ctx.ItemImages.Add(itemImage);
                    ctx.SaveChanges();
                }


            }
            return RedirectToAction("ItemDetails", new { code = id });

        }
        [HttpPost]
        public ActionResult SaveAttributes(ItemDetailsForViewDto attributeList,string code)
        {
            //ViewBag.id = id;
            //var response = ItemManager.UpdateItemAttribute(attributeList.ItemAttributes,code);

            return RedirectToAction("ItemDetails", new { code = code });

        }
    }
}