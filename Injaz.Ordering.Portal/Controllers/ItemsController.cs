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
using Injaz.Ordering.BusinessLayer.Managers;
using Injaz.Ordering.BusinessLayer.Dtos;
using System.Configuration;
using Injaz.Ordering.Portal.Authorization;
using Injaz.Ordering.BusinessLayer.Integration;
using System.Text;
using System.IO;
using BusinessLayer.Utilities;
using System.Reflection;

namespace Injaz.Ordering.Portal.Controllers
{
    [Auth]
    public class ItemsController : BaseController
    {
        private SFAEntities db = new SFAEntities();

        // GET: Items
        public ActionResult Index()
        {
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            ViewBag.Brands = new SelectList(db.Brands.ToList(), "Id", "Name");
            ViewBag.Categories = new SelectList(db.ItemCategories.ToList(), "Id", "Name");
            return View(); 
        }
        public ActionResult IntegrateItem(string ItemCode)
        {
            var item = IntegratoionManager.IntegrateItemsBySKU(User.Identity.GetUserId(), ItemCode);
            return RedirectToAction("ItemDetails", new { code = ItemCode });

        }
        public ActionResult Bundles()
        {
            var items = db.Items.Where(i=>i.IsBundle==true).Include(i => i.Brand).Include(i => i.ItemCategory);
            return View(items.ToList());
        }

        // GET: Items/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Item item = db.Items.Find(id);
            if (item == null)
            {
                return HttpNotFound();
            }
            return View(item);
        }
        public ActionResult BundleDetails(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Item item = db.Items.Find(id);
            if (item == null)
            {
                return HttpNotFound();
            }
            return View(item);
        }

        // GET: Items/Create
        public ActionResult Create()
        {
            ViewBag.Model = new SelectList(db.ItemModels, "Code", "Name");
            ViewBag.ColorCode = new SelectList(db.ItemColors, "Code", "Name");
            ViewBag.BrandId = new SelectList(db.Brands, "Id", "Name");
            ViewBag.CategoryId = new SelectList(db.ItemCategories, "Id", "Name");
            return View();
        }

        // POST: Items/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Item item, HttpPostedFileBase file)
        {
            var itemCodeExist = db.Items.FirstOrDefault(i => i.Code == item.Code);
            if(itemCodeExist!=null)
            {
                ViewBag.msg = "Item Code Already Exist";
                ViewBag.BrandId = new SelectList(db.Brands, "Id", "Name", item.BrandId);
                ViewBag.CategoryId = new SelectList(db.ItemCategories, "Id", "Name", item.CategoryId);
                return View(item);
            }
            if (ModelState.IsValid)
            {

                //string extension = System.IO.Path.GetExtension(file.FileName);
                //string newFileName = Guid.NewGuid() + extension;
                //string physicalPath = Server.MapPath("~/upload/" + newFileName);
                //// save image in folder
                //file.SaveAs(physicalPath);

                //item.ImagePath = "/upload/" + newFileName;
                //if (file != null)
                //{
                //    string extension = System.IO.Path.GetExtension(file.FileName);
                //    string newFileName = Guid.NewGuid() + extension;
                //    string physicalPath = Server.MapPath("~/upload/" + newFileName);
                //    // save image in folder
                //    file.SaveAs(physicalPath);
                //    item.ImagePath = "/upload/" + newFileName;
                //}
              
                item.IsActive = true;
                item.Cost = 0;
                //item.Price = 0;
                if(!string.IsNullOrEmpty(item.ColorCode))
                {
                    item.ColorName = db.ItemColors.FirstOrDefault(color => color.Code == item.ColorCode).Name;
                }
               
                item.CreatedBy = User.Identity.GetUserId();
                item.CreatedDate = DateTime.Now;
                item.IsBundle = false;

                db.Items.Add(item);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Model = new SelectList(db.ItemModels, "Code", "Name", item.Model);
            ViewBag.ColorCode = new SelectList(db.ItemColors, "Code", "Name", item.ColorCode);
            ViewBag.BrandId = new SelectList(db.Brands, "Id", "Name", item.BrandId);
            ViewBag.CategoryId = new SelectList(db.ItemCategories, "Id", "Name", item.CategoryId);
            return View(item);
        }

        public ActionResult BundleCreate()
        {
            ViewBag.Model = new SelectList(db.ItemModels, "Code", "Name");
            ViewBag.ColorCode = new SelectList(db.ItemColors, "Code", "Name");
            ViewBag.BrandId = new SelectList(db.Brands, "Id", "Name");
            ViewBag.CategoryId = new SelectList(db.ItemCategories, "Id", "Name");
            return View();
        }

        // POST: Items/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BundleCreate(Item item, HttpPostedFileBase file)
        {
            var itemCodeExist = db.Items.FirstOrDefault(i => i.Code == item.Code);
            if (itemCodeExist != null)
            {
                ViewBag.msg = "Item Code Already Exist";
                ViewBag.BrandId = new SelectList(db.Brands, "Id", "Name", item.BrandId);
                ViewBag.CategoryId = new SelectList(db.ItemCategories, "Id", "Name", item.CategoryId);
                return View(item);
            }
            if (ModelState.IsValid)
            {

                //string extension = System.IO.Path.GetExtension(file.FileName);
                //string newFileName = Guid.NewGuid() + extension;
                //string physicalPath = Server.MapPath("~/upload/" + newFileName);
                //// save image in folder
                //file.SaveAs(physicalPath);

                //item.ImagePath = "/upload/" + newFileName;
                if (file != null)
                {
                    string extension = System.IO.Path.GetExtension(file.FileName);
                    string newFileName = Guid.NewGuid() + extension;
                    string physicalPath = Server.MapPath("~/upload/" + newFileName);
                    // save image in folder
                    file.SaveAs(physicalPath);
                    item.ImagePath = "http://85.195.107.2:8080/upload/" + newFileName;
                    //item.ImagePath = "/upload/" + newFileName;
                }

                item.IsActive = true;
                item.Cost = 0;
          
                if (!string.IsNullOrEmpty(item.ColorCode))
                {
                    item.ColorName = db.ItemColors.FirstOrDefault(color => color.Code == item.ColorCode).Name;
                }
                item.IsBundle = true;
                item.CreatedBy = User.Identity.GetUserId();
                item.CreatedDate = DateTime.Now;
                db.Items.Add(item);
                db.SaveChanges();
                return RedirectToAction("Bundles");
            }
            ViewBag.Model = new SelectList(db.ItemModels, "Code", "Name", item.Model);
            ViewBag.ColorCode = new SelectList(db.ItemColors, "Code", "Name", item.ColorCode);
            ViewBag.BrandId = new SelectList(db.Brands, "Id", "Name", item.BrandId);
            ViewBag.CategoryId = new SelectList(db.ItemCategories, "Id", "Name", item.CategoryId);
            return View(item);
        }

        // GET: Items/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Item item = db.Items.Find(id);
            if (item == null)
            {
                return HttpNotFound();
            }
            ViewBag.Model = new SelectList(db.ItemModels, "Code", "Name", item.Model);
            ViewBag.ColorCode = new SelectList(db.ItemColors, "Code", "Name", item.ColorCode);
            ViewBag.BrandId = new SelectList(db.Brands, "Id", "Name", item.BrandId);
            ViewBag.CategoryId = new SelectList(db.ItemCategories, "Id", "Name", item.CategoryId);
            return View(item);
        }

        // POST: Items/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Item item, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string extension = System.IO.Path.GetExtension(file.FileName);
                    string newFileName = Guid.NewGuid() + extension;
                    string physicalPath = Server.MapPath("~/upload/" + newFileName);
                    // save image in folder
                    file.SaveAs(physicalPath);
                    item.ImagePath = "http://85.195.107.2:8080/upload/" + newFileName;
                    //item.ImagePath = "/upload/" + newFileName;
                }
                if (!string.IsNullOrEmpty(item.ColorCode))
                {
                    item.ColorName = db.ItemColors.FirstOrDefault(color => color.Code == item.ColorCode).Name;
                }
                item.IsBundle = false;
                item.ModifiedBy = User.Identity.GetUserId();
                item.LastModified = DateTime.Now;
                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Model = new SelectList(db.ItemModels, "Code", "Name", item.Model);
            ViewBag.ColorCode = new SelectList(db.ItemColors, "Code", "Name", item.ColorCode);
            ViewBag.BrandId = new SelectList(db.Brands, "Id", "Name", item.BrandId);
            ViewBag.CategoryId = new SelectList(db.ItemCategories, "Id", "Name", item.CategoryId);
            return View(item);
        }
        public ActionResult BundleEdit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Item item = db.Items.Find(id);
            if (item == null)
            {
                return HttpNotFound();
            }
            ViewBag.Model = new SelectList(db.ItemModels, "Code", "Name", item.Model);
            ViewBag.ColorCode = new SelectList(db.ItemColors, "Code", "Name", item.ColorCode);
            ViewBag.BrandId = new SelectList(db.Brands, "Id", "Name", item.BrandId);
            ViewBag.CategoryId = new SelectList(db.ItemCategories, "Id", "Name", item.CategoryId);
            return View(item);
        }

        // POST: Items/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BundleEdit(Item item, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string extension = System.IO.Path.GetExtension(file.FileName);
                    string newFileName = Guid.NewGuid() + extension;
                    string physicalPath = Server.MapPath("~/upload/" + newFileName);
                    // save image in folder
                    file.SaveAs(physicalPath);
                    //item.ImagePath = "/upload/" + newFileName;
                    item.ImagePath = "http://85.195.107.2:8080/upload/" + newFileName;
                }
                if (!string.IsNullOrEmpty(item.ColorCode))
                {
                    item.ColorName = db.ItemColors.FirstOrDefault(color => color.Code == item.ColorCode).Name;
                }
                item.IsBundle = true;
                item.ModifiedBy = User.Identity.GetUserId();
                item.LastModified = DateTime.Now;
                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Bundles");
            }
            ViewBag.Model = new SelectList(db.ItemModels, "Code", "Name", item.Model);
            ViewBag.ColorCode = new SelectList(db.ItemColors, "Code", "Name", item.ColorCode);
            ViewBag.BrandId = new SelectList(db.Brands, "Id", "Name", item.BrandId);
            ViewBag.CategoryId = new SelectList(db.ItemCategories, "Id", "Name", item.CategoryId);
            return View(item);
        }
        // GET: Items/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Item item = db.Items.Find(id);
            if (item == null)
            {
                return HttpNotFound();
            }
            return View(item);
        }

        // POST: Items/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            Item item = db.Items.Find(id);
            db.Items.Remove(item);
            db.SaveChanges();
            return RedirectToAction("Index");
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

            string url = imageBaseUrl + item;

            return Redirect(url);
        }

        public ActionResult DeleteImage(int id)
        {
            var item = ItemManager.DeleteImage(id);
            return RedirectToAction("ItemDetails", new { code = item });

        }
        public ActionResult AddImage(string id)
        {
            ViewBag.id = id;
            var itemImage = new ItemImage();
            return PartialView(itemImage);

        }
        [HttpPost]
        public ActionResult AddImage(HttpPostedFileBase file, ItemImage itemImage, string id)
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

                    itemImage.ImagePath = "/upload/" + newFileName;
                    itemImage.CreatedBy = User.Identity.GetUserId();
                    itemImage.CreatedDate = DateTime.Now;
                    itemImage.ItemCode = id;
                    itemImage.IsActive = true;
                    
                    
                        if (itemImage.IsTopImage)
                        {
                            itemImage.ImageType = 0;
                        }
                        else
                        {
                            itemImage.ImageType = 1;
                        }
                    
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


                    if (itemImage.IsTopImage)
                    {
                        itemImage.ImageType = 0;
                    }
                    else
                    {
                        itemImage.ImageType = 1;
                    }

                    ctx.ItemImages.Add(itemImage);
                    ctx.SaveChanges();
                }


            }
            return RedirectToAction("ItemDetails", new { code = id });

        }
        [HttpPost]
        public ActionResult SaveAttributes(ItemDetailsForViewDto attributeList, string code)
        {
            //ViewBag.id = id;
           // var response = ItemManager.UpdateItemAttribute(attributeList.ItemAttributes, code);

            return RedirectToAction("ItemDetails", new { code = code });

        }


        public ActionResult SearchItem()
        {
            var userid = User.Identity.GetUserId();
            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userid);
            ViewBag.Brands = new SelectList(db.Brands.ToList(), "Id", "Name");
            ViewBag.Categories = new SelectList(db.ItemCategories.ToList(), "Id", "Name");
            return View();
        }
        [HttpPost]
        public ActionResult SearchItemSubmit(SearchItem searchItem)
        {
            var result = ItemManager.SearchItemsPortal(searchItem);
            string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();
            foreach (var item in result)
            {
                item.ImagePath = imageBaseUrl + item.ImagePath;
            }
            return PartialView(result.ToList());
        }

        [HttpPost]
        public JsonResult SearchItemPaged()
        {
            try
            {
                // Get DataTables parameters - DataTables sends data as form data
                int draw = 1;
                int start = 0;
                int length = 10;
                
                var drawParam = Request.Params["draw"] ?? Request.Form["draw"];
                var startParam = Request.Params["start"] ?? Request.Form["start"];
                var lengthParam = Request.Params["length"] ?? Request.Form["length"];
                
                if (!string.IsNullOrEmpty(drawParam))
                    int.TryParse(drawParam, out draw);
                if (!string.IsNullOrEmpty(startParam))
                    int.TryParse(startParam, out start);
                if (!string.IsNullOrEmpty(lengthParam))
                    int.TryParse(lengthParam, out length);
                
                // Ensure minimum page size
                if (length <= 0)
                {
                    length = 10;
                }

                // Build search item from form data
                var searchItem = new SearchItem
                {
                    BrandId = string.IsNullOrEmpty(Request.Form["BrandId"]) ? null : Request.Form["BrandId"],
                    CategoryId = string.IsNullOrEmpty(Request.Form["CategoryId"]) ? null : Request.Form["CategoryId"],
                    IsActive = !string.IsNullOrEmpty(Request.Form["IsActive"]) && Request.Form["IsActive"].ToLower() == "true" ? (bool?)true : null,
                    IsBundle = !string.IsNullOrEmpty(Request.Form["IsBundle"]) && Request.Form["IsBundle"].ToLower() == "true" ? (bool?)true : null,
                    PageNumber = length > 0 ? (start / length) + 1 : 1,
                    PageSize = length
                };

                // Get paged results
                var pagedResult = ItemManager.SearchItemsPortalPaged(searchItem);
                string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"]?.ToString() ?? "";
                
                // Format data for DataTables
                var data = pagedResult.Data.Select(item => new
                {
                    Code = item.Code ?? "",
                    Name = item.Name ?? "",
                    NameAr = item.NameAr ?? "",
                    TagName = item.TagName ?? "",
                    Price = item.Price,
                    BrandName = item.Brand?.Name ?? "",
                    Model = item.Model ?? "",
                    CategoryName = item.ItemCategory?.Name ?? "",
                    IsActive = item.IsActive,
                    IsBundle = item.IsBundle,
                    ImagePath = !string.IsNullOrEmpty(item.ImagePath) ? imageBaseUrl + item.ImagePath : ""
                }).ToList();

                var result = new
                {
                    draw = draw,
                    recordsTotal = pagedResult.TotalRecords,
                    recordsFiltered = pagedResult.FilteredRecords,
                    data = data
                };

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                System.Diagnostics.Debug.WriteLine($"SearchItemPaged Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                
                // Return error response in DataTables format
                var errorResult = new
                {
                    draw = Request.Form["draw"] != null ? int.Parse(Request.Form["draw"]) : 1,
                    recordsTotal = 0,
                    recordsFiltered = 0,
                    data = new List<object>(),
                    error = ex.Message
                };
                
                return Json(errorResult, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult IndexPaged()
        {
            try
            {
                // Get DataTables parameters - DataTables sends data as form data
                int draw = 1;
                int start = 0;
                int length = 10;
                
                var drawParam = Request.Params["draw"] ?? Request.Form["draw"];
                var startParam = Request.Params["start"] ?? Request.Form["start"];
                var lengthParam = Request.Params["length"] ?? Request.Form["length"];
                
                if (!string.IsNullOrEmpty(drawParam))
                if (!string.IsNullOrEmpty(drawParam))
                    int.TryParse(drawParam, out draw);
                if (!string.IsNullOrEmpty(startParam))
                    int.TryParse(startParam, out start);
                if (!string.IsNullOrEmpty(lengthParam))
                    int.TryParse(lengthParam, out length);
                
                // Ensure minimum page size
                if (length <= 0)
                {
                    length = 10;
                }

                // Build search item from form data
                var brandId = Request.Params["BrandId"] ?? Request.Form["BrandId"];
                var categoryId = Request.Params["CategoryId"] ?? Request.Form["CategoryId"];
                var isActiveParam = Request.Params["IsActive"] ?? Request.Form["IsActive"];
                var isBundleParam = Request.Params["IsBundle"] ?? Request.Form["IsBundle"];
                var searchText = Request.Params["SearchText"] ?? Request.Form["SearchText"];
                
                var searchItem = new SearchItem
                {
                    BrandId = string.IsNullOrEmpty(brandId) ? null : brandId,
                    CategoryId = string.IsNullOrEmpty(categoryId) ? null : categoryId,
                    IsActive = !string.IsNullOrEmpty(isActiveParam) && isActiveParam.ToLower() == "true" ? (bool?)true : null,
                    IsBundle = !string.IsNullOrEmpty(isBundleParam) && isBundleParam.ToLower() == "true" ? (bool?)true : null,
                    SearchText = string.IsNullOrWhiteSpace(searchText) ? null : searchText.Trim(),
                    PageNumber = length > 0 ? (start / length) + 1 : 1,
                    PageSize = length
                };

                // Get paged results
                var pagedResult = ItemManager.SearchItemsPortalPaged(searchItem);
                string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"]?.ToString() ?? "";
                
                // Format data for DataTables
                var data = pagedResult.Data.Select(item => new
                {
                    Code = item.Code ?? "",
                    Name = item.Name ?? "",
                    NameAr = item.NameAr ?? "",
                    TagName = item.TagName ?? "",
                    Price = item.Price,
                    BrandName = item.Brand?.Name ?? "",
                    Model = item.Model ?? "",
                    CategoryName = item.ItemCategory?.Name ?? "",
                    IsActive = item.IsActive,
                    IsBundle = item.IsBundle,
                    ImagePath = !string.IsNullOrEmpty(item.ImagePath) ? imageBaseUrl + item.ImagePath : ""
                }).ToList();

                var result = new
                {
                    draw = draw,
                    recordsTotal = pagedResult.TotalRecords,
                    recordsFiltered = pagedResult.FilteredRecords,
                    data = data
                };

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                System.Diagnostics.Debug.WriteLine($"IndexPaged Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                
                // Return error response in DataTables format
                int errorDraw = 1;
                var drawParam = Request.Params["draw"] ?? Request.Form["draw"];
                if (!string.IsNullOrEmpty(drawParam))
                    int.TryParse(drawParam, out errorDraw);
                
                var errorResult = new
                {
                    draw = errorDraw,
                    recordsTotal = 0,
                    recordsFiltered = 0,
                    data = new List<object>(),
                    error = ex.Message
                };
                
                return Json(errorResult, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Get all items for export (optimized query - only selects needed fields)
        /// </summary>
        private IQueryable<object> GetAllItemsForExport(SearchItem searchItem)
        {
            var predicate = PredicateBuilder.True<Item>();
            
            if (searchItem.IsActive.HasValue)
            {
                predicate = predicate.And(i => i.IsActive == searchItem.IsActive.Value);
            }
            if (searchItem.IsBundle.HasValue)
            {
                predicate = predicate.And(i => i.IsBundle == searchItem.IsBundle.Value);
            }
            if (!string.IsNullOrEmpty(searchItem.BrandId))
            {
                predicate = predicate.And(i => i.BrandId == searchItem.BrandId);
            }
            if (!string.IsNullOrEmpty(searchItem.CategoryId))
            {
                predicate = predicate.And(i => i.CategoryId == searchItem.CategoryId);
            }

            // Add text search filter - search in Code, Name, or NameAr
            if (!string.IsNullOrEmpty(searchItem.SearchText))
            {
                var searchText = searchItem.SearchText.Trim().ToLower();
                predicate = predicate.And(i => 
                    (i.Code != null && i.Code.ToLower().Contains(searchText)) ||
                    (i.Name != null && i.Name.ToLower().Contains(searchText)) ||
                    (i.NameAr != null && i.NameAr.ToLower().Contains(searchText))
                );
            }

            // Optimized query - only select the fields we need for export
            // Use AsNoTracking() to reduce memory usage and improve performance
            var query = db.Items
                .AsNoTracking()
                .Where(predicate)
                .Select(i => new
                {
                    Code = i.Code ?? "",
                    Name = i.Name ?? "",
                    NameAr = i.NameAr ?? "",
                    TagName = i.TagName ?? "",
                    Price = i.Price,
                    BrandName = i.Brand != null ? i.Brand.Name : "",
                    Model = i.Model ?? "",
                    CategoryName = i.ItemCategory != null ? i.ItemCategory.Name : "",
                    IsActive = i.IsActive ? "Yes" : "No",
                    IsBundle = i.IsBundle ? "Yes" : "No"
                })
                .OrderBy(i => i.Code);

            return query;
        }

        /// <summary>
        /// Export all items to CSV
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public ActionResult ExportToCsv()
        {
            try
            {
                var searchText = Request.Form["SearchText"];
                
                var searchItem = new SearchItem
                {
                    BrandId = Request.Form["BrandId"],
                    CategoryId = Request.Form["CategoryId"],
                    IsActive = !string.IsNullOrEmpty(Request.Form["IsActive"]) && Request.Form["IsActive"].ToLower() == "true" ? (bool?)true : null,
                    IsBundle = !string.IsNullOrEmpty(Request.Form["IsBundle"]) && Request.Form["IsBundle"].ToLower() == "true" ? (bool?)true : null,
                    SearchText = string.IsNullOrWhiteSpace(searchText) ? null : searchText.Trim()
                };

                var items = GetAllItemsForExport(searchItem).ToList();

                using (var memoryStream = new MemoryStream())
                {
                    // Use UTF-8 with BOM encoding
                    var utf8WithBom = new UTF8Encoding(true);
                    using (var writer = new StreamWriter(memoryStream, utf8WithBom, 1024, true))
                    {
                        // Write header
                        writer.WriteLine("Code,Name,NameAr,TagName,Price,Brand Name,Model,Category Name,IsActive,IsBundle");

                        // Write data rows
                        foreach (var item in items)
                        {
                            var props = item.GetType().GetProperties();
                            var getValue = new Func<string, string>(name => 
                            {
                                var prop = props.FirstOrDefault(p => p.Name == name);
                                var value = prop?.GetValue(item);
                                if (value == null) return "";
                                // Ensure proper string conversion
                                return value.ToString();
                            });
                            
                            writer.WriteLine($"{EscapeCsvField(getValue("Code"))}," +
                                           $"{EscapeCsvField(getValue("Name"))}," +
                                           $"{EscapeCsvField(getValue("NameAr"))}," +
                                           $"{EscapeCsvField(getValue("TagName"))}," +
                                           $"{EscapeCsvField(getValue("Price"))}," +
                                           $"{EscapeCsvField(getValue("BrandName"))}," +
                                           $"{EscapeCsvField(getValue("Model"))}," +
                                           $"{EscapeCsvField(getValue("CategoryName"))}," +
                                           $"{EscapeCsvField(getValue("IsActive"))}," +
                                           $"{EscapeCsvField(getValue("IsBundle"))}");
                        }
                    }

                    // Return file with proper encoding headers
                    Response.ContentType = "text/csv; charset=utf-8";
                    Response.ContentEncoding = Encoding.UTF8;
                    return File(memoryStream.ToArray(), "text/csv; charset=utf-8", $"Items_Export_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
                }
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(HttpStatusCode.InternalServerError, "Error exporting to CSV: " + ex.Message);
            }
        }

        /// <summary>
        /// Export all items to Excel
        /// </summary>
        [HttpPost]
        public ActionResult ExportToExcel()
        {
            try
            {
                var searchText = Request.Form["SearchText"];
                
                var searchItem = new SearchItem
                {
                    BrandId = Request.Form["BrandId"],
                    CategoryId = Request.Form["CategoryId"],
                    IsActive = !string.IsNullOrEmpty(Request.Form["IsActive"]) && Request.Form["IsActive"].ToLower() == "true" ? (bool?)true : null,
                    IsBundle = !string.IsNullOrEmpty(Request.Form["IsBundle"]) && Request.Form["IsBundle"].ToLower() == "true" ? (bool?)true : null,
                    SearchText = string.IsNullOrWhiteSpace(searchText) ? null : searchText.Trim()
                };

                var items = GetAllItemsForExport(searchItem).ToList();

                // Create Excel content (CSV format with Excel MIME type)
                var excel = new StringBuilder();
                excel.AppendLine("Code\tName\tNameAr\tTagName\tPrice\tBrand Name\tModel\tCategory Name\tIsActive\tIsBundle");

                foreach (var item in items)
                {
                    var props = item.GetType().GetProperties();
                    var getValue = new Func<string, string>(name => 
                    {
                        var prop = props.FirstOrDefault(p => p.Name == name);
                        return prop?.GetValue(item)?.ToString() ?? "";
                    });
                    
                    excel.AppendLine($"{getValue("Code")}\t" +
                                    $"{getValue("Name")}\t" +
                                    $"{getValue("NameAr")}\t" +
                                    $"{getValue("TagName")}\t" +
                                    $"{getValue("Price")}\t" +
                                    $"{getValue("BrandName")}\t" +
                                    $"{getValue("Model")}\t" +
                                    $"{getValue("CategoryName")}\t" +
                                    $"{getValue("IsActive")}\t" +
                                    $"{getValue("IsBundle")}");
                }

                // Add UTF-8 BOM (Byte Order Mark) so Excel recognizes the encoding correctly
                var utf8WithBom = new UTF8Encoding(true);
                var bytes = utf8WithBom.GetBytes(excel.ToString());
                return File(bytes, "application/vnd.ms-excel; charset=utf-8", $"Items_Export_{DateTime.Now:yyyyMMdd_HHmmss}.xls");
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(HttpStatusCode.InternalServerError, "Error exporting to Excel: " + ex.Message);
            }
        }

        /// <summary>
        /// Export all items to PDF (returns CSV for now, can be enhanced with PDF library)
        /// </summary>
        [HttpPost]
        public ActionResult ExportToPdf()
        {
            try
            {
                var searchText = Request.Form["SearchText"];
                
                var searchItem = new SearchItem
                {
                    BrandId = Request.Form["BrandId"],
                    CategoryId = Request.Form["CategoryId"],
                    IsActive = !string.IsNullOrEmpty(Request.Form["IsActive"]) && Request.Form["IsActive"].ToLower() == "true" ? (bool?)true : null,
                    IsBundle = !string.IsNullOrEmpty(Request.Form["IsBundle"]) && Request.Form["IsBundle"].ToLower() == "true" ? (bool?)true : null,
                    SearchText = string.IsNullOrWhiteSpace(searchText) ? null : searchText.Trim()
                };

                var items = GetAllItemsForExport(searchItem).ToList();

                // For PDF, we'll return a formatted text file (can be enhanced with a PDF library like iTextSharp)
                var pdf = new StringBuilder();
                pdf.AppendLine("ITEMS EXPORT REPORT");
                pdf.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                pdf.AppendLine(new string('=', 100));
                pdf.AppendLine();

                foreach (var item in items)
                {
                    var props = item.GetType().GetProperties();
                    var getValue = new Func<string, string>(name => 
                    {
                        var prop = props.FirstOrDefault(p => p.Name == name);
                        return prop?.GetValue(item)?.ToString() ?? "";
                    });
                    
                    pdf.AppendLine($"Code: {getValue("Code")}");
                    pdf.AppendLine($"Name: {getValue("Name")}");
                    pdf.AppendLine($"NameAr: {getValue("NameAr")}");
                    pdf.AppendLine($"Price: {getValue("Price")}");
                    pdf.AppendLine($"Brand: {getValue("BrandName")}");
                    pdf.AppendLine($"Category: {getValue("CategoryName")}");
                    pdf.AppendLine(new string('-', 100));
                }

                var bytes = Encoding.UTF8.GetBytes(pdf.ToString());
                return File(bytes, "application/pdf", $"Items_Export_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(HttpStatusCode.InternalServerError, "Error exporting to PDF: " + ex.Message);
            }
        }

        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return "";

            // If field contains comma, quote, or newline, wrap in quotes and escape quotes
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            {
                return "\"" + field.Replace("\"", "\"\"") + "\"";
            }
            return field;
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
