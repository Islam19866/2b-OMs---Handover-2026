using AutoMapper;
using BusinessLayer.Utilities;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Injaz.Rest.Integration.Models;
using System.Net;
using Injaz.Ordering.BusinessLayer.Integration;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace Injaz.Ordering.BusinessLayer.Managers
{
   public class ItemManager
    {
        public static string TranslateText(string input, string languagePair)
        {
            string url = String.Format("https://translate.google.com/?sl=en&tl={1}&text={0}&op=translate", input, languagePair);
            WebClient webClient = new WebClient();
            webClient.Encoding = System.Text.Encoding.UTF8;
            string result = webClient.DownloadString(url);
            result = result.Substring(result.IndexOf("<span title=\"") + "<span title=\"".Length);
            result = result.Substring(result.IndexOf(">") + 1);
            result = result.Substring(0, result.IndexOf("</span>"));
            return result.Trim();
        }

       
        public static bool ImportCategoriesfromERP(List<ProductERP> productERPList, string UserID)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var CategoryList = ctx.ItemCategories.Select(b => b.Code).Distinct().ToList();
                List<ItemCategory> newItemCategories = new List<ItemCategory>();


                foreach (string cat in CategoryList)

                {
                    if (cat != null)
                    {
                        if (ctx.ItemCategories.Where(i => i.Code == cat).Count() == 0)
                        {
                            newItemCategories.Add(new ItemCategory
                            {
                                Id = cat,
                                Name = cat,
                                NameAr = cat,
                                Code = cat,
                                Description = cat,
                                IsActive = true,
                                IsTrackedBySerial = false,
                                CreatedBy = UserID,
                                CreatedDate = DateTime.Now
                            });
                        }
                    }
                }
                

                try
                {
                    ctx.ItemCategories.AddRange(newItemCategories);
                    ctx.SaveChanges();

                }
                catch (Exception ex)
                {
                    throw;

                }
            }
            return true;
        }
        public static bool ImportBrandsfromERP(List<ProductERP> productERPList, string UserID)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var BrandsList = productERPList.Select(b => b.Brand).Distinct().ToList();
                List<Brand> newItemBrands = new List<Brand>();
                //var newERPBrandsList = productERPList.Select(p => p.Brand).Distinct()
                //    .Where(c => !BrandsList.Contains(c) & !string.IsNullOrEmpty(c))
                //    .ToList();
                try
                {
                    foreach (var brand in BrandsList)

                    {
                        if (brand != null)
                        {
                            if (ctx.Brands.Where(b => b.Code == brand).Count() == 0)
                            {
                                newItemBrands.Add(new Brand
                                {
                                    Id = brand,
                                    Name = brand,
                                    NameAr = brand,
                                    Code = brand,
                                    Description = brand,
                                    IsActive = true,
                                    CreatedBy = UserID,
                                    CreatedDate = DateTime.Now
                                });
                            }


                        }
                    }
                    ctx.Brands.AddRange(newItemBrands);

                    ctx.SaveChanges();
                }
                catch (Exception ex)
                {
                    throw;

                }
                return true;
            }

        }
        public static bool ImportItemsfromERP(List<ProductERP> productERPList, string UserID)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
               // var itemlist = new List<Item>();
                var BrandList = ctx.Brands.Select(b => b.Id).ToList();
                var CategoryList = ctx.ItemCategories.Select(b => b.Id).ToList();

                foreach (ProductERP product in productERPList
                                    .Where(p=>BrandList.Contains(p.Brand) 
                                    && CategoryList.Contains(p.Category)
                                    )
                            )
                {
                    try
                    {

                   
                    Item itemindb = ctx.Items.Where(i => i.Code == product.Sku).FirstOrDefault();
                    if (itemindb == null)
                    {
                        Item _item = new Item();
                        _item.BrandId = product.Brand;
                        _item.CategoryId = product.Category;
                        _item.Code = product.Sku;
                        _item.Name = product.Title + product.Sku;
                        _item.NameAr = product.Title + product.Sku;
                        _item.Model = product.ShortDesc;
                        _item.Description = product.Title;
                        _item.DescriptionAr = product.Title;
                        _item.Cost = 0;
                        _item.Price = Convert.ToDecimal(product.Price);
                        _item.IsBundle = false;
                        _item.CreatedBy = UserID;
                        _item.CreatedDate = DateTime.Now;
                        _item.DisplayOrder = 1;
                        _item.ImagePath = "";
                        _item.IsActive = product.ItemStatus == "AC" ? true : false;
                        _item.IsNewArrival = true;
                       ctx.Items.Add(_item);

                    }
                    else
                    {
                        // update
                        itemindb.BrandId = product.Brand;
                       itemindb.CategoryId = product.Category;
                       // itemindb.Code = product.Sku;
                        itemindb.Cost = 0;
                        itemindb.Price = Convert.ToDecimal(product.Price);
                       // itemindb.ModifiedBy = UserID;
                        itemindb.LastModified = DateTime.Now;
                        //itemindb.IsActive = product.ItemStatus == "AC" ? true : false; 
                        
                    }
                        ctx.SaveChanges();

                         
                    }
                    catch (Exception ex)
                    {

                        ExceptionLoManager.LogException(ex.Message, "Update ERP Items", "");

                        throw;
                    }
                }

                //try
                //{
                //   // ctx.Items.AddRange(itemlist);
                //    ctx.SaveChanges();

                //}
                //catch (Exception ex)
                //{
                //    ExceptionLoManager.LogException(ex.Message, "Update ERP Items", "");

                //    throw;
                //}
            }
            return true;
        }
       

        public static bool UpdateItemsfromMagento(List<AllProductsList> productERPList, string UserID, int language , int pageId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var itemlist = new List<Item>();
                //var ItemIndbList = ctx.Items.Select(b => b.Code).ToList();
                var CategoryList = ctx.ItemCategories.ToList();
                try
                {
                    foreach (AllProductsList product in productERPList)
                {

                    Item itemindb = ctx.Items.Where(i => i.Code == product.sku).FirstOrDefault();
                    if (itemindb != null)
                    {
                     
                        // update
                        if (language == 1)
                        {
                            // itemindb.CategoryId = CategoryList.Contains product.categories.FirstOrDefault().name;
                            itemindb.ExternalId=pageId;
                            itemindb.Name = product.name + ' ' +product.sku;
                            itemindb.Description = product.name + ' ' + product.sku;
                            itemindb.ModifiedBy = UserID;
                            itemindb.LastModified = DateTime.Now;
                            if(!string.IsNullOrEmpty(product.thumbNail))
                                itemindb.ImagePath = product.thumbNail;
                            ItemAttributesManager.UpdateItemAttributesValue(product.sku, product.properties, language,UserID);
                            ItemImagesManager.UpdateItemImages(product.sku, product.imageGallery, language, UserID);
                        }
                        if (language == 2)
                        {
                            //itemindb.CategoryId = product.categories.FirstOrDefault().name;
                            itemindb.NameAr = product.name + ' ' + itemindb.Code;
                            itemindb.DescriptionAr = product.name + ' ' + itemindb.Code;
                            itemindb.ModifiedBy = UserID;
                            itemindb.LastModified = DateTime.Now;
                            if (!string.IsNullOrEmpty(product.thumbNail))
                                itemindb.ImagePath = product.thumbNail;
                            ItemAttributesManager.UpdateItemAttributesValue(product.sku, product.properties, language, UserID);
                            //ItemImagesManager.UpdateItemImages(product.sku, product.imageGallery, language, UserID);
                        }

                    }
                    else
                    {
                        ExceptionLoManager.LogException(product.sku, "Magento Items-SKU not exist", language.ToString());
                    }
                    ctx.SaveChanges();

                }
                
                //   // ctx.SaveChanges();

                //    // throw new Exception(string.Format("Exist Items : {0} Not Exist Items : {1}", itemsInCount.ToString(), itemsOutCount.ToString()));
                //}
                //catch (ValidationException exception)
                //{
                //    ExceptionLoManager.LogException(exception.ValidationAttribute + " ValidationResult : " + exception.ValidationResult + " InnerException " + exception.InnerException, "Update Magento Items", " Page# " + pageId.ToString());

                }

                catch (Exception ex)
                {
                    ExceptionLoManager.LogException(ex.Message + " InnerException : " + ex.InnerException, "Update Magento Items",  " Page# " + pageId.ToString());
                    
                    throw;
                }

            }
                
                return true;
            
        }
        public static bool UpdateItemfromMagentoBySKU(ItemDetails product, string UserID, int language)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
         
                    Item itemindb = ctx.Items.Where(i => i.Code == product.sku).FirstOrDefault();
                    if (itemindb != null)
                    {

                        // update
                        if (language == 1)
                        {
                            // itemindb.CategoryId = CategoryList.Contains product.categories.FirstOrDefault().name;
                            itemindb.Name = product.name;
                            itemindb.Description = product.description;
                            itemindb.ModifiedBy = UserID;
                            itemindb.LastModified = DateTime.Now;
                            itemindb.ImagePath = product.productImage;
                            ItemAttributesManager.UpdateItemAttributesValue(product.sku, product.properties, language, UserID);
                            ItemImagesManager.UpdateItemImages(product.sku, product.imageGallery, language, UserID);
                        }
                        if (language == 2)
                        {
                            //itemindb.CategoryId = product.categories.FirstOrDefault().name;
                            itemindb.NameAr = product.name;
                            itemindb.DescriptionAr = product.description;
                            itemindb.ModifiedBy = UserID;
                            itemindb.LastModified = DateTime.Now;
                            itemindb.ImagePath = product.productImage;
                            ItemAttributesManager.UpdateItemAttributesValue(product.sku, product.properties, language, UserID);
                            //ItemImagesManager.UpdateItemImages(product.sku, product.imageGallery, language, UserID);
                        }

                    }

                try
                {
                    ctx.SaveChanges();

                    // throw new Exception(string.Format("Exist Items : {0} Not Exist Items : {1}", itemsInCount.ToString(), itemsOutCount.ToString()));
                }

                catch (Exception ex)
                {
                    ExceptionLoManager.LogException(ex.Message + " InnerException : " + ex.InnerException, "Update Magento Items by SKU", " Page# " + product.sku);
                    throw;
                }

            }

            return true;

        }

        public static bool ImportItemStockfromERP(List<ProductERP> productERPList, string UserID)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                try
                {

               // var stockList = new List<WarehouseStock>();
                //var BrandList = ctx.Brands.Select(b => b.Code).ToList();
                //var CategoryList = ctx.ItemCategories.Select(b => b.Code).ToList();
                var items = ctx.Items.Select(i => i.Code).ToList();

                foreach (ProductERP product in productERPList
                                    .Where(p => items.Contains(p.Sku)  
                                    )
                            )
                {

                    //Item itemindb = ctx.Items.Where(i => i.Code == product.Sku).FirstOrDefault();
                    WarehouseStock stockindb = ctx.WarehouseStocks.Where(i => i.ItemCode == product.Sku & i.WarehouseCode=="99").FirstOrDefault();

                    if (stockindb == null)
                    {
                        WarehouseStock stock = new WarehouseStock();
                        stock.ItemCode = product.Sku;
                        stock.WarehouseCode = "99";
                        stock.Qty = (int)(product.TotalQuantity);
                        
                       ctx.WarehouseStocks.Add(stock);
                    }
                    else
                    {
                        // update
                     stockindb.Qty= (int)(product.TotalQuantity);
                            stockindb.AllocatedQty = 0;
                    }

                        ctx.SaveChanges();
                    }

              
                   // ctx.WarehouseStocks.AddRange(stockList);
                   // ctx.SaveChanges();

                }
                catch (Exception ex)
                {
                    ExceptionLoManager.LogException(ex.Message, "ImportItemStockfromERP", JsonConvert.SerializeObject(ex));

                    throw;

                }
            }
            return true;
        }

        //public static void ItemPriceUpdate(ProductPrice price)
        //{

        //    SFAEntities db = new SFAEntities();
        //    Item  item;
        //    item = db.Items.Where(p => p.Code == price.ItemCode).FirstOrDefault();

        //    if (item != null)
        //    {
        //        item.Price = price.Amount;
        //        item.LastModified = DateTime.Now;

        //            db.SaveChanges();
        //    }



        //}

        public static string GetItemNameByCode(string ItemCode)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var item = ctx.Items.Where(i => i.Code == ItemCode).FirstOrDefault();
                if (item != null)
                    return item.Name;
                else
                    return "";
            }

        }

        public static List<Item> GetAllDBItems()
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                //var ItemPaginationCount = ctx.AppSettings.FirstOrDefault().CategoriesPagginationCount;
                var Items = ctx.Items.Where(i=> i.IsActive & string.IsNullOrEmpty(i.ImagePath) ).ToList();
                return Items;
            }

        }

        public static List<Item> GetAllActiveItems()
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                //var ItemPaginationCount = ctx.AppSettings.FirstOrDefault().CategoriesPagginationCount;
                var Items = ctx.Items.Where(i => i.IsActive).ToList();
                return Items;
            }

        }

        public static IEnumerable<ItemDto> GetAllItems()
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var ItemPaginationCount = ctx.AppSettings.FirstOrDefault().CategoriesPagginationCount;
                var Items = ctx.Items.Where(item => item.IsActive ==true);
                return MyMapper.MappList<Item, ItemDto>(Items);
            }

        }
        public static IEnumerable<ItemDto> GetAllItemsTest()
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var ItemPaginationCount = ctx.AppSettings.FirstOrDefault().CategoriesPagginationCount;
                var Items = ctx.Items.Where(item => item.IsActive == true).OrderBy(i=>i.Code).Take(100);
                return MyMapper.MappList<Item, ItemDto>(Items);
            }

        }
        public static IEnumerable<ItemDto> GetItemsByIndex(int Index)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                //var ItemPaginationCount = ctx.AppSettings.FirstOrDefault().ItemsPagginationCount;
                var ItemPaginationCount = 10;
                var Items = ctx.Items.Where(item => item.IsActive == true).OrderBy(item => item.Code)
                    .Skip(ItemPaginationCount * Index)
                    .Take(ItemPaginationCount); ;
                return MyMapper.MappList<Item, ItemDto>(Items);
            }

        }
        public static IEnumerable<ItemDto> GetItemsByBrandIndexing(int Index,string brandId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var ItemPaginationCount = ctx.AppSettings.FirstOrDefault().ItemsPagginationCount;
                var Items = ctx.Items.Where(item => item.IsActive == true&&item.BrandId== brandId).OrderBy(item => item.Code)
                    .Skip(ItemPaginationCount * Index)
                    .Take(ItemPaginationCount); 
                return MyMapper.MappList<Item, ItemDto>(Items);
            }

        }
        public static IEnumerable<ItemDto> GetAllItemsByBrand( string brandId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var ItemPaginationCount = ctx.AppSettings.FirstOrDefault().ItemsPagginationCount;
                var Items = ctx.Items.Where(item => item.IsActive == true && item.BrandId == brandId);
                return MyMapper.MappList<Item, ItemDto>(Items);
            }

        }
        public static IEnumerable<ItemDto> GetItemsByCategoryIndexing(int Index, string catgegoryId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var ItemPaginationCount = ctx.AppSettings.FirstOrDefault().ItemsPagginationCount;
                var Items = ctx.Items.Where(item => item.IsActive == true && item.CategoryId == catgegoryId).OrderBy(item => item.Code)
                    .Skip(ItemPaginationCount * Index)
                    .Take(ItemPaginationCount); 
                return MyMapper.MappList<Item, ItemDto>(Items);
            }

        }
        public static IEnumerable<ItemDto> GetAllItemsByModelId( string ModelId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                var Items = ctx.Items.Where(item => item.IsActive && (item.Model == ModelId||item.Code==ModelId));
                return MyMapper.MappList<Item, ItemDto>(Items);
            }

        }
        public static ItemDetailsDto GetItemDetails(string ItemId,string partnerId="")
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                var whCode = ctx.Partners.Find(partnerId).InventWarehouseId;
                var _item = ctx.Items.FirstOrDefault(item => item.IsActive == true && item.Code == ItemId);
                var attributeList = new List<ItemAttributesDto>();
                var imagesList = new List<ItemImagesDto>();
                var detailsImagesList = new List<ItemImagesDto>();

                attributeList = _item.ItemAttributes.Where(att=>!string.IsNullOrEmpty(att.Value)).ToList().ConvertAll(i => new ItemAttributesDto()
                {
                    //AttributeName = i.Attribute.Name,
                    AttributeNameAr =  i.AttributeName,
                    Value=i.Value,
                    
                    //ValueAr=i.ValueAr
                });

                var images = _item.ItemImages.Where(i => i.ImageType == 0);
                var detailsImages = _item.ItemImages.Where(i => i.ImageType == 1);
                imagesList = images.ToList().ConvertAll(i => new ItemImagesDto()
                {
                    Description = i.Description,
                    ImagePath=i.ImagePath,
                   
                   
                });

                detailsImagesList = detailsImages.ToList().ConvertAll(i => new ItemImagesDto()
                {
                    Description = i.Description,
                    ImagePath = i.ImagePath,
                    

                });

                
                //List<ItemSerchResponseDto> bundleItems = new List<ItemSerchResponseDto>();
                List<ItemBundleDto> bundleList = new List<ItemBundleDto>();
                if (_item.IsBundle)
                {
                    var bundles = ctx.BundelItems.Where
                        (i => i.BundleCode.Trim().ToLower() == _item.Code.Trim().ToLower()).ToList();//.Select(i=>i.ItemCode).ToList();

                    bundleList =  bundles.ConvertAll(i => new ItemBundleDto()
                    {
                       
                       // Code=i.Item1.Code,
                        Name= string.IsNullOrEmpty( i.ItemCode)? i.ModelCode:i.ItemCode,
                        //TagName=i.Item1.TagName,
                        //Price=i.Item1.Price,
                        //ImagePath=i.Item1.ImagePath,
                        //ParentBundleCode=ItemId,
                        Qty=i.Qty

                    });

                    //var itemsInBundle = ctx.Items.Where(i => bundles.Contains(i.Code)).ToList();

                    

                    //MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                    //{
                       
                        
                    //    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.ParentBundleCode,
                    //        i => i.MapFrom(o => ItemId));

                    //});


                    //IEnumerable< ItemSerchResponseDto> allitems= MyMapper.MappList<Item, ItemSerchResponseDto>(itemsInBundle,mapperConfig);
                    //bundleItems = allitems.ToList();



                }
                var itemDetailsDto = new ItemDetailsDto()
                {
                    ItemImages = imagesList,
                    ItemAttributes = attributeList,
                    Price=_item.Price,
                    Code = _item.Code,
                    Description = _item.Description,
                    DescriptionAr = _item.DescriptionAr,
                    Name = _item.Name,
                    ItemDetalisImages=detailsImagesList,
                    NameAr = _item.NameAr,
                    ImagePath= _item.ImagePath,
                    BundleItems = bundleList
                    //BundleItems=bundleItems
                };

                if (_item.DiscountValue.HasValue && _item.DiscountValue.Value>0)
                {
                    itemDetailsDto.Price = itemDetailsDto.Price - _item.DiscountValue.Value;
                }

                if (_item.DiscountPercentage.HasValue && _item.DiscountPercentage.Value > 0)
                {
                    var mul = (Convert.ToDecimal(_item.DiscountPercentage) / 100m) * _item.Price;
                    itemDetailsDto.Price = itemDetailsDto.Price - mul;
                }

               

                var stock= ctx.WarehouseStocks.FirstOrDefault(i => i.WarehouseCode == whCode && i.ItemCode == _item.Code);
                if (stock !=null && !_item.IsBundle )
                {
                    var avQty= stock.Qty;
                    if (avQty>0)
                    {
                        itemDetailsDto.Qty = avQty;
                        
                    }
                    
                }

                if (_item.IsBundle )
                {
                    itemDetailsDto.Qty = 15;
                }


                return itemDetailsDto;
            }



        }

       

        public static IEnumerable<ItemSerchResponseDto> GetUserFavourites(string userId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                
                
                var favourites = ctx.UserFavourites.Where(i => i.UserId == userId  && i.IsActive).Select(o => o.ItemId);

                var items = ctx.Items.Where(i => favourites.Contains(i.Code));


                


                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.CategoryName,
                        i => i.MapFrom(o => o.ItemCategory.Name));
                   

                    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.IsFavourite,
                       i => i.MapFrom(o => true));

                });
                var result = MyMapper.MappList<Item, ItemSerchResponseDto>(items, mapperConfig);



                //string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();


                //MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                //{
                //    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.CategoryName,
                //        i => i.MapFrom(o => o.ItemCategory.Name));
                //    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.ImagePath,
                //        i => i.MapFrom(o => imageBaseUrl + o.ImagePath));


                //});
                //var result = MyMapper.MappList<Item, ItemSerchResponseDto>(items, mapperConfig);
                //var query = context.People
                //   .GroupBy(p => p.name)
                //   .Select(g => new { name = g.Key, count = g.Count() });

                return result;
            }

        }

        public static IEnumerable<ItemSerchResponseDto> SearchTopSaleItems(ItemSearch itemSearch, string userId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                var query = ctx.SalesDetials
                   .GroupBy(p => p.ItemId)
                   .Select(g => new { Code = g.Key, Value = g.Sum(i=>i.Total) }).OrderByDescending(o=>o.Value).Take(10);

                var codes = query.Select(i => i.Code);
                var predicate = PredicateBuilder.True<Item>();
                
                predicate = predicate.And(Item => Item.Price > 0);
                predicate = predicate.And(item => item.IsActive == true);

                var Items = ctx.Items.Where(predicate).OrderBy(item => codes.Contains( item.Code));

                var favourites = ctx.UserFavourites.Where(i => i.UserId == userId && i.IsActive).Select(o => o.ItemId);


                string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();


                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.CategoryName,
                        i => i.MapFrom(o => o.ItemCategory.Name));
                    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.ImagePath,
                        i => i.MapFrom(o => imageBaseUrl + o.ImagePath));

                });
                var result = MyMapper.MappList<Item, ItemSerchResponseDto>(Items, mapperConfig);

                foreach (var item in result)
                {
                    if (favourites.Contains(item.Code))
                    {
                        item.IsFavourite = true;
                    }

                }


                return result;
            }

        }


        public static IEnumerable<ItemSerchResponseDto> SearchItems(ItemSearch itemSearch,string userId,string partnerId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                string wh = ctx.Partners.Find(partnerId).InventWarehouseId;
                List<string> codes= ctx.WarehouseStocks.Where(i => i.WarehouseCode == wh && 
                (i.Qty - i.AllocatedQty) > 0).Select(i=>i.ItemCode).ToList();
                var predicate = PredicateBuilder.True<Item>();

                if(!string.IsNullOrEmpty(itemSearch.CatgegoryId))
                {
                    if (itemSearch.CatgegoryId.Contains(','))
                    {
                        var lst = itemSearch.CatgegoryId.Split(',');
                        predicate = predicate.And(Item => lst.Contains( Item.CategoryId));
                    }
                    else
                    {
                        predicate = predicate.And(Item => Item.CategoryId == itemSearch.CatgegoryId);
                    }
                    
                }
                if (!string.IsNullOrEmpty(itemSearch.BrandId))
                {
                    predicate = predicate.And(Item => Item.BrandId == itemSearch.BrandId);
                }
                if (!string.IsNullOrEmpty(itemSearch.ItemId) && itemSearch.ItemId.Length >= 2)
                {
                    predicate = predicate.And(Item => Item.Code == itemSearch.ItemId || Item.Code.Contains(itemSearch.ItemId));
                }
                if (!string.IsNullOrEmpty(itemSearch.ItemName) && itemSearch.ItemName.Length >= 2)
                {
                    predicate = predicate.And(Item => Item.Name == itemSearch.ItemName || Item.Name.Contains(itemSearch.ItemName));
                }
              
                if (!string.IsNullOrEmpty(itemSearch.ItemNameAr))
                {
                    predicate = predicate.And(Item => Item.NameAr == itemSearch.ItemNameAr);
                }

                if (itemSearch.FromPrice.HasValue && itemSearch.ToPrice.HasValue)
                {
                    predicate = predicate.And(Item => Item.Price >= itemSearch.FromPrice && Item.Price <= itemSearch.ToPrice);
                }
               

                predicate = predicate.And(Item => Item.Price > 0);
                predicate = predicate.And(item => item.IsActive == true );
                //predicate = predicate.And(Item => codes.Contains(Item.Code));
                predicate = predicate.And(item => !item.IsBundle && !item.DiscountValue.HasValue  && !item.DiscountPercentage.HasValue);

                var Items = ctx.Items.Where( predicate ).OrderBy(item=>item.Code).Skip(10 * itemSearch.Index)
                    .Take(10);

                var favourites = ctx.UserFavourites.Where(i => i.UserId == userId && i.IsActive).Select(o=>o.ItemId);
                
                string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();
               
                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.CategoryName,
                        i => i.MapFrom(o => o.ItemCategory.Name));
                    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.ImagePath,
                        i => i.MapFrom(o => imageBaseUrl+ o.ImagePath));

                });

                var result =MyMapper.MappList<Item, ItemSerchResponseDto>(Items, mapperConfig);

                foreach (var item in result)
                {
                    if(favourites.Contains(item.Code))
                    {
                        item.IsFavourite = true;
                    }
                   
                }
              
                
                return result;
            }

        }

        public static IEnumerable<ItemSerchResponseDto> SearchItemDeals(ItemSearch itemSearch, string userId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var predicate = PredicateBuilder.True<Item>();

                if (!string.IsNullOrEmpty(itemSearch.CatgegoryId))
                {
                    if (itemSearch.CatgegoryId.Contains(','))
                    {
                        var lst = itemSearch.CatgegoryId.Split(',');
                        predicate = predicate.And(Item => lst.Contains(Item.CategoryId));
                    }
                    else
                    {
                        predicate = predicate.And(Item => Item.CategoryId == itemSearch.CatgegoryId);
                    }

                }
                if (!string.IsNullOrEmpty(itemSearch.BrandId))
                {
                    predicate = predicate.And(Item => Item.BrandId == itemSearch.BrandId);
                }
                if (!string.IsNullOrEmpty(itemSearch.ItemId) && itemSearch.ItemId.Length >= 2)
                {
                    predicate = predicate.And(Item => Item.Code == itemSearch.ItemId || Item.Code.Contains(itemSearch.ItemId));
                }
                if (!string.IsNullOrEmpty(itemSearch.ItemName) && itemSearch.ItemName.Length >= 2)
                {
                    predicate = predicate.And(Item => Item.Name == itemSearch.ItemName || Item.Name.Contains(itemSearch.ItemName));
                }

                if (!string.IsNullOrEmpty(itemSearch.ItemNameAr))
                {
                    predicate = predicate.And(Item => Item.NameAr == itemSearch.ItemNameAr);
                }

                if (itemSearch.FromPrice.HasValue && itemSearch.ToPrice.HasValue)
                {
                    predicate = predicate.And(Item => Item.Price >= itemSearch.FromPrice && Item.Price <= itemSearch.ToPrice);
                }

                predicate = predicate.And(item => item.IsActive == true&& item.ExpireDate>=DateTime.Now);
                predicate = predicate.And(item => item.IsBundle || item.DiscountValue != null || item.DiscountPercentage != null);
                

                var Items = ctx.Items.Where(predicate).OrderBy(item => item.Code).Skip(10 * itemSearch.Index)
                    .Take(10);

                
                

                var favourites = ctx.UserFavourites.Where(i => i.UserId == userId && i.IsActive).Select(o => o.ItemId);


                string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();


                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.CategoryName,
                        i => i.MapFrom(o => o.ItemCategory.Name));
                    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.ImagePath,
                        i => i.MapFrom(o => imageBaseUrl + o.ImagePath));

                });
                var result = MyMapper.MappList<Item, ItemSerchResponseDto>(Items, mapperConfig);

                
                foreach (var item in result)
                {
                    if (favourites.Contains(item.Code))
                    {
                        item.IsFavourite = true;
                    }

                    item.OldPrice = item.Price;
                    if (item.DiscountValue != null)
                    {
                        item.Price = item.Price - item.DiscountValue;
                        

                    }
                    if (item.DiscountPercentage != null)
                    {
                        var mul = (Convert.ToDecimal(item.DiscountPercentage) / 100m) * item.Price;
                        item.Price = item.Price - mul;
                    }

                }


                return result;
            }

        }

        public static bool AddFavourite(string userId,string itemCode)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var item = ctx.UserFavourites.FirstOrDefault(i => i.UserId == userId && i.ItemId == itemCode);

                if (item!=null)
                {
                    item.IsActive = !item.IsActive;
                    
                    ctx.SaveChanges();
                    return true;
                }
                else
                {
                    UserFavourite fav = new UserFavourite()
                    {
                        IsActive = true,
                        ItemId = itemCode,
                        UserId = userId
                    };

                    ctx.UserFavourites.Add(fav);
                    ctx.SaveChanges();

                    return true;
                }
                
            }

        }

        public static ItemDetailsForViewDto GetItemDetailsForView(string ItemId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                var _item = ctx.Items.FirstOrDefault(item =>  item.Code == ItemId);
                var attributeListindb = ctx.Attributes.Where(a=>a.IsActive==true).ToList(); ;
                var attributeList = new List<ItemAttributesDto>();
                var imagesList = new List<ItemImagesDto>();

                foreach (var att in attributeListindb)
                {
                    var attDto = new ItemAttributesDto();
                    attDto.AttributeName = att.Name;
                    attDto.AttributeNameAr = att.NameAr;
                    try
                    {
                        var valu = ctx.ItemAttributes.FirstOrDefault(i => i.ItemCode == _item.Code && i.AttributeName == att.Id.ToString()).Value;
                        attDto.Value = ctx.ItemAttributes.FirstOrDefault(i => i.ItemCode == _item.Code && i.AttributeName == att.Id.ToString()).Value;
                    }
                    catch 
                    {

                         attDto.Value = "";
                    }
                    //var valu= ctx.ItemAttributes.FirstOrDefault(i => i.ItemCode == _item.Code && i.AttributeId == att.Id).Value;
                    //attDto.Value = ctx.ItemAttributes.FirstOrDefault(i=>i.ItemCode== _item.Code&&i.AttributeId== att.Id).Value;
                    attributeList.Add(attDto);
                }



                //attributeList = _item.ItemAttributes.ToList().ConvertAll(i => new ItemAttributesDto()
                //{
                //    AttributeName = i.Attribute.Name,
                //    AttributeNameAr = i.Attribute.NameAr,
                //    Value = i.Value
                //});

                //foreach (var item in _item.ItemImages)
                //{

                //}
                imagesList = _item.ItemImages.ToList().ConvertAll(i => new ItemImagesDto()
                {
                    Description = i.Description,
                    ImagePath = i.ImagePath,
                    Id=i.Id,
                    Name=i.Name,
                    NameAr=i.NameAr,
                    IsTopImage=i.IsTopImage

                });
                //string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();
                //foreach (var itemimg in imagesList)
                //{
                //    if(!itemimg.ImagePath.Contains("http"))
                //    {
                //        itemimg.ImagePath = "http://" + itemimg.ImagePath;
                //    }

                //}
                var itemDetailsDto = new ItemDetailsForViewDto()
                {
                    ItemImages = imagesList,
                    ItemAttributes = attributeList.OrderByDescending(a=>a.Value).ToList(),
                    Price = _item.Price,
                    Code = _item.Code,
                    Description = _item.Description,
                    DescriptionAr = _item.DescriptionAr,
                    BrandName=_item.Brand.Name,
                    CategoryNAme=_item.ItemCategory is null?"": _item.ItemCategory.Name,
                    Name = _item.Name,
                    NameAr = _item.NameAr,
                    ExpireDate=_item.ExpireDate

                };

                return itemDetailsDto;
            }

        }

        public static string GetImageUrl (int ImageId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                return  ctx.ItemImages.FirstOrDefault(image => image.Id == ImageId).ImagePath;
            }
        }
        public static string DeleteImage(int ImageId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
               
                try
                {
                    var imageindb = ctx.ItemImages.FirstOrDefault(image => image.Id == ImageId);
                    var itemcode = imageindb.ItemCode;
                    ctx.ItemImages.Remove(imageindb);
                    ctx.SaveChanges();
                    return itemcode;
                }
                catch 
                {
                    return "faild";


                }
                 
            }
        }
        
        public static IEnumerable<ItemSerchResponseDto> GetNewArrivals(string partnerId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                string wh = ctx.Partners.Find(partnerId).InventWarehouseId;

                List<string> codes = ctx.WarehouseStocks.Where(i => i.WarehouseCode == wh &&
               (i.Qty - i.AllocatedQty) > 0).Select(i => i.ItemCode).ToList();

                var Items = ctx.Items.Where(i=>i.IsNewArrival==true //&& codes.Contains(i.Code) 
                &&i.IsActive==true).OrderBy(item => item.DisplayOrder);
                
                string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();


                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.CategoryName,
                        i => i.MapFrom(o => o.ItemCategory.Name));
                    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.ImagePath,
                        i => i.MapFrom(o => imageBaseUrl + o.ImagePath));

                });

                
                var result = MyMapper.MappList<Item, ItemSerchResponseDto>(Items, mapperConfig);
                return result;
            }

        }

        public static IEnumerable<Item> SearchItemsPortal(SearchItem searchItem)
        {
            using (SFAEntities ctx = new SFAEntities())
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

                var items = ctx.Items.Where(predicate).Include(i => i.Brand).Include(i => i.ItemCategory).Include(i=>i.AspNetUser);
                return items.ToList();
            }

        }

        public static PagedResponse<Item> SearchItemsPortalPaged(SearchItem searchItem)
        {
            using (SFAEntities ctx = new SFAEntities())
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

                // Get total records without any filters (for recordsTotal in DataTables)
                int totalRecords = ctx.Items.Count();

                // Apply filters and get filtered count
                var query = ctx.Items.Where(predicate).Include(i => i.Brand).Include(i => i.ItemCategory).Include(i => i.AspNetUser);
                int filteredRecords = query.Count();
                
                // Apply paging
                int skip = (searchItem.PageNumber - 1) * searchItem.PageSize;
                var items = query.OrderBy(i => i.Code)
                    .Skip(skip)
                    .Take(searchItem.PageSize)
                    .ToList();

                return new PagedResponse<Item>
                {
                    Data = items,
                    TotalRecords = totalRecords,
                    FilteredRecords = filteredRecords
                };
            }

        }

        public static IEnumerable<ItemSerchResponseDto> GetItemsByModel( string ModelId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var predicate = PredicateBuilder.True<Item>();
                predicate = predicate.And(Item => Item.Model == ModelId || Item.Code==ModelId);
                predicate = predicate.And(Item => Item.Price > 0);
                predicate = predicate.And(item => item.IsActive);

                var Items = ctx.Items.Where(predicate).OrderBy(item => item.Code);
                string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();


                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.CategoryName,
                        i => i.MapFrom(o => o.ItemCategory.Name));
                    cfg.CreateMap<Item, ItemSerchResponseDto>().ForMember(x => x.ImagePath,
                        i => i.MapFrom(o => imageBaseUrl + o.ImagePath));

                });
                var result = MyMapper.MappList<Item, ItemSerchResponseDto>(Items, mapperConfig);

                return result;
            }

        }

        public static IEnumerable<BrandStock> GetItemStock(string partnerId,string key)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var partner = ctx.Partners.Find(partnerId);
                List<WarehouseStock> stock = new List<WarehouseStock>();
                if (!string.IsNullOrEmpty(key))
                {
                    stock = ctx.WarehouseStocks.Where(i => i.WarehouseCode == partner.InventWarehouseId &&
                     (i.Item.Name.Contains(key) || i.Item.NameAr.Contains(key)
                     || i.Item.Brand.Name.Contains(key))).ToList();
                }
                else
                {
                    stock = ctx.WarehouseStocks.Where(i => i.WarehouseCode == partner.InventWarehouseId).ToList();
                }
                
                List< ItemStockDto> model= stock.ConvertAll(i => new ItemStockDto()
                {
                    ItemId=i.ItemCode,
                    ItemName=i.Item.Name,
                    Brand=i.Item.Brand.Name,
                    Stock=i.Qty-i.AllocatedQty
                });

                var brands = model.Select(i => i.Brand).Distinct();
                List<BrandStock> stockModel = new List<BrandStock>();
                foreach (var item in brands)
                {
                   List<ItemStockDto> lst=  model.Where(i => i.Brand == item).ToList();
                    stockModel.Add(
                        new BrandStock()
                        {
                            Brand = item,
                            Stock = lst
                        });
                }

                return stockModel;
            }

        }
    }
}
