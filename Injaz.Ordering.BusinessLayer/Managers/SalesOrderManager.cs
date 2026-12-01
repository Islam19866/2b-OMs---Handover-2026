using AutoMapper;
using BusinessLayer.Utilities;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Injaz.Ordering.BusinessLayer.Utilites;
using System.Configuration;
using System.Transactions;


namespace Injaz.Ordering.BusinessLayer.Managers
{
   public class SalesOrderManager
    {
       
        public static IEnumerable<SalesOrderDto> GetSalesOrders()
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var salesOrders = ctx.SalesOrders.Include(o => o.SalesStatus).Include(o => o.Customer).ToList();
                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.CustomerName,
                        i => i.MapFrom(o => o.Customer.ShopName));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.PartnerName,
                      i => i.MapFrom(o => o.Partner.Name));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.DeliveryStatuName,
                      i => i.MapFrom(o => o.DeliveryStatus.Value));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.StatusName,
                      i => i.MapFrom(o => o.SalesStatus.Name));
                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.SalesDetials,
                    i => i.MapFrom(o => o.SalesDetials));
                });
                return MyMapper.MappList<SalesOrder, SalesOrderDto>(salesOrders, mapperConfig);
            }

        }
        public static IEnumerable<SalesOrder> GetSalesOrdersList(bool IsReturn=false)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                //var user = ctx.AspNetUsers.FirstOrDefault(u => u.Id == UserId);
                if (IsReturn)
                {
                    var salesOrders = ctx.SalesOrders.Where(o => o.IsReturn == IsReturn).Include(o => o.SalesStatus).Include(o => o.Customer).Include(o => o.Partner)
                    .Include(o => o.AspNetUser1).Include(o => o.AspNetUser).Include(o => o.Customer.CustomerType).ToList();
                    return salesOrders;

                }
                else
                {
                    var salesOrders = ctx.SalesOrders.Where(o => o.IsReturn == IsReturn | o.IsReturn == null).Include(o => o.SalesStatus).Include(o => o.Customer).Include(o => o.Partner)
                    .Include(o => o.AspNetUser1).Include(o => o.AspNetUser).Include(o => o.Customer.CustomerType).ToList();
                    return salesOrders;

                }
            }


        }
        public static IEnumerable<SalesOrder> GetAllSalesOrdersByUserPartner(string UserId, bool IsReturn = false)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                ctx.Database.CommandTimeout = 200;
                var user = ctx.AspNetUsers.FirstOrDefault(u => u.Id == UserId);
                var salesOrders = ctx.SalesOrders.Where(order=>order.PartnerId==user.PartnerId &&  order.IsReturn == IsReturn).Include(o => o.SalesStatus).Include(o => o.Customer).Include(o => o.Partner)
                    .Include(o => o.AspNetUser1).Include(o => o.AspNetUser).Include(o => o.Customer.CustomerType).ToList();
                return salesOrders;


            }

        }

        public static IEnumerable<SalesOrder> GetAllSalesOrders()
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var salesOrders = ctx.SalesOrders.Include(o => o.SalesStatus).Include(o => o.Customer).Include(o => o.Partner)
                    .Include(o => o.AspNetUser1).ToList();
                return salesOrders;


            }

        }
        public static IEnumerable<SalesOrderDto> GetSalesOrdersByCustomerId(int CustomerId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var salesOrders = ctx.SalesOrders.Where(salesorder=>salesorder.CustomerId== CustomerId).ToList();
                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.CustomerName,
                        i => i.MapFrom(o => o.Customer.ShopName));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.PartnerName,
                      i => i.MapFrom(o => o.Partner.Name));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.DeliveryStatuName,
                      i => i.MapFrom(o => o.DeliveryStatus.Value));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.StatusName,
                      i => i.MapFrom(o => o.SalesStatus.Name));
                });
                return MyMapper.MappList<SalesOrder, SalesOrderDto>(salesOrders, mapperConfig);
            }

        }
        public static SalesOrderDto GetSalesOrdersById(int Id)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var salesOrder = ctx.SalesOrders.FirstOrDefault(salesorder => salesorder.Id == Id);
                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.CustomerName,
                        i => i.MapFrom(o => o.Customer.ShopName));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.PartnerName,
                      i => i.MapFrom(o => o.Partner.Name));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.DeliveryStatuName,
                      i => i.MapFrom(o => o.DeliveryStatus.Value));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.StatusName,
                      i => i.MapFrom(o => o.SalesStatus.Name));
                });
                return MyMapper.Map<SalesOrder, SalesOrderDto>(salesOrder, mapperConfig);
            }

        }
        public static SalesOrder GetSalesOrdersDetailsById(int Id)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var salesOrder = ctx.SalesOrders.Include(o => o.SalesStatus).Include(o => o.Customer).Include(o => o.Partner).
                    Include(o => o.SalesDetials).Include(o => o.AspNetUser1).Include(o => o.AspNetUser).Include(o => o.SalesDetials.Select(s => s.Item))
                    .FirstOrDefault(salesorder => salesorder.Id == Id);
                return salesOrder;
            }

        }

        public static SalesOrderDto GetSalesOrdersPortalById(int Id)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var salesOrder = ctx.SalesOrders.FirstOrDefault(salesorder => salesorder.Id == Id);
                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.CustomerName,
                        i => i.MapFrom(o => o.Customer.ShopName));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.PartnerName,
                      i => i.MapFrom(o => o.Partner.Name));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.DeliveryStatuName,
                      i => i.MapFrom(o => o.DeliveryStatus.Value));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.StatusName,
                      i => i.MapFrom(o => o.SalesStatus.Name));
                });
                return MyMapper.Map<SalesOrder, SalesOrderDto>(salesOrder, mapperConfig);
            }

        }

        public static IEnumerable<SalesOrderDto> GetSalesOrdersByUser(string UserId , bool IsReturn=false)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var salesOrderDtoList = new List<SalesOrderDto>();
                var salesOrders = ctx.SalesOrders.Where(salesorder => salesorder.CreatedBy == UserId && salesorder.IsReturn==IsReturn).ToList();
                foreach (var item in salesOrders)
                {
                    var details = MyMapper.MappList<SalesDetial, SalesDetialDto>(item.SalesDetials);
                    var salesOrderDto = new SalesOrderDto()
                    {
                        Id = item.Id,
                        CustomerId = item.CustomerId,
                        CreatedDate = item.CreatedDate,
                        PartnerId = item.PartnerId,
                        CustomerName = item.Customer.ShopName,
                        PartnerName = item.Partner.Name,
                        SalesNumber = item.SalesNumber,
                        StatusName = item.SalesStatus.Name,
                        Total = item.Total,
                        DeliveryStatuName = item.SalesStatus.Name,
                        DeliveryDate = item.DeliveryDate,
                        DeliveryNote = item.DeliveryNote,
                        DeliveryReasonName = item.DeliveryNote,
                        IntegrationNumber = item.IntegrationNumber,
                        SalesDetials = details.ToList()
                    };
                    salesOrderDtoList.Add(salesOrderDto);
                }

                return salesOrderDtoList;
                //MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                //{
                //    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.CustomerName,
                //        i => i.MapFrom(o => o.Customer.ShopName));

                //    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.PartnerName,
                //      i => i.MapFrom(o => o.Partner.Name));

                //    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.DeliveryStatuName,
                //      i => i.MapFrom(o => o.DeliveryStatus.Value));

                //    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.StatusName,
                //      i => i.MapFrom(o => o.SalesStatus.Name));
                //});
                //return MyMapper.MappList<SalesOrder, SalesOrderDto>(salesOrders, mapperConfig);
            }

        }

        public static IEnumerable<SalesOrderDto> GetSalesOrdersByPartnerId(string PartnerId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var salesOrderDtoList = new List<SalesOrderDto>();
                var salesOrders = ctx.SalesOrders.Where(salesorder => salesorder.PartnerId == PartnerId).ToList();
                foreach (var item in salesOrders)
                {
                    var details = MyMapper.MappList<SalesDetial, SalesDetialDto>(item.SalesDetials);
                    var salesOrderDto = new SalesOrderDto()
                    {
                        Id = item.Id,
                        CustomerId = item.CustomerId,
                        CreatedDate = item.CreatedDate,
                        PartnerId = item.PartnerId,
                        CustomerName = item.Customer.ShopName,
                        PartnerName = item.Partner.Name,
                        SalesNumber = item.SalesNumber,
                        StatusName = item.SalesStatus.Name,
                        Total = item.Total,
                        DeliveryStatuName=item.SalesStatus.Name,
                        DeliveryDate=item.DeliveryDate,
                        DeliveryNote=item.DeliveryNote,
                        DeliveryReasonName=item.DeliveryNote,
                        IntegrationNumber = item.IntegrationNumber,
                        SalesDetials = details.ToList()
                    };
                    salesOrderDtoList.Add(salesOrderDto);
                }

                return salesOrderDtoList;

                
            }

        }


        public static IEnumerable<SalesOrderDto> GetNotAcceptedSalesOrders(string userId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                 var custs= ctx.Customers.Where(i => i.SalesRepId == userId && i.IsActive).Select(o => o.Id).ToList();
                var salesOrderDtoList = new List<SalesOrderDto>();
                var salesOrders = ctx.SalesOrders.Where(salesorder => custs.Contains(salesorder.CustomerId) && salesorder.StausId==17 ).ToList();
                foreach (var item in salesOrders)
                {
                    var details = MyMapper.MappList<SalesDetial, SalesDetialDto>(item.SalesDetials);
                    var salesOrderDto = new SalesOrderDto()
                    {
                        Id = item.Id,
                        CustomerId = item.CustomerId,
                        CreatedDate = item.CreatedDate,
                        PartnerId = item.PartnerId,
                        CustomerName = item.Customer.ShopName,
                        PartnerName = item.Partner.Name,
                        SalesNumber = item.SalesNumber,
                        StatusName = item.SalesStatus.Name,
                        Total = item.Total,
                        DeliveryStatuName = item.SalesStatus.Name,
                        DeliveryDate = item.DeliveryDate,
                        DeliveryNote = item.DeliveryNote,
                        DeliveryReasonName = item.DeliveryNote,
                        IntegrationNumber = item.IntegrationNumber,
                        SalesDetials = details.ToList()
                    };
                    salesOrderDtoList.Add(salesOrderDto);
                }

                return salesOrderDtoList;


            }

        }

        public static IEnumerable<SalesOrderDto> GetSalesOrdersByStatusId(string userId,int StatusId)
        {
            string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();
            
            using (SFAEntities ctx = new SFAEntities())
            {
                var custs = ctx.Customers.Where(i => i.IsActive && i.SalesRepId == userId).Select(o=>o.Id);
                var salesOrderDtoList = new List<SalesOrderDto>();
                List<SalesOrder> salesOrders = new List<SalesOrder>();

                if (StatusId ==0)
                {
                    salesOrders = ctx.SalesOrders.Where(salesorder => custs.Contains(salesorder.CustomerId) || salesorder.CreatedBy==userId).ToList();

                }
                else
                {
                    salesOrders = ctx.SalesOrders.Where(salesorder => (custs.Contains(salesorder.CustomerId) || salesorder.CreatedBy == userId) && salesorder.StausId == StatusId  ).ToList();
                }
               
                foreach (var item in salesOrders)
                {


                    MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                    {
                        cfg.CreateMap<SalesDetial, SalesDetialDto>().ForMember(x => x.ItemName,
                            i => i.MapFrom(o => o.Item.Name));

                        cfg.CreateMap<SalesDetial, SalesDetialDto>().ForMember(x => x.ImagePath,
                          i => i.MapFrom(o => imageBaseUrl+ o.Item.ImagePath));

                       
                    });

                    var details = MyMapper.MappList<SalesDetial, SalesDetialDto>(item.SalesDetials,mapperConfig);
                    List<SalesDetialDto> detailsModel = new List<SalesDetialDto>();
                    var detalisList = details.Where(i => i.ParentItemId == null);
                    foreach (var itm in detalisList)
                    {
                        
                        if (itm.IsBundleItem)
                        {
                            itm.IsBundle = true;
                            itm.Childs = details.Where(i => i.ParentItemId == itm.ItemId).ToList();
                        }
                        detailsModel.Add(itm);

                    }
                    var salesOrderDto = new SalesOrderDto()
                    {
                        Id = item.Id,
                        CustomerId = item.CustomerId,
                        CreatedDate = item.CreatedDate,
                        PartnerId = item.PartnerId,
                        CustomerName = item.Customer.ShopName,
                        PartnerName = item.Partner.Name,
                        SalesNumber = item.SalesNumber,
                        StatusName = item.SalesStatus.Name,
                        CustomerLocation = item.Customer.Location,
                        CustomerAddress=item.Customer.Address,
                        CustomerPhone =item.Customer.Mobile,
                        Total = item.Total,
                        DeliveryStatuName = item.SalesStatus.Name,
                        DeliveryDate = item.DeliveryDate,
                        DeliveryNote = item.DeliveryNote,
                        DeliveryReasonName = item.DeliveryNote,
                        IntegrationNumber = item.IntegrationNumber,
                        SalesDetials = detailsModel
                    };
                    salesOrderDtoList.Add(salesOrderDto);
                }
                salesOrderDtoList = salesOrderDtoList.OrderByDescending(i => i.CreatedDate).ToList();
                return salesOrderDtoList;
                
                //MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                //{
                //    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.CustomerName,
                //        i => i.MapFrom(o => o.Customer.ShopName));

                //    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.PartnerName,
                //      i => i.MapFrom(o => o.Partner.Name));

                //    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.DeliveryStatuName,
                //      i => i.MapFrom(o => o.DeliveryStatus.Value));

                //    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.StatusName,
                //      i => i.MapFrom(o => o.SalesStatus.Name));
                //});
                //return MyMapper.MappList<SalesOrder, SalesOrderDto>(salesOrders, mapperConfig);
            }

        }

        public static IEnumerable<SalesOrderDto> SearchSalesOrders(SearchSalesOrderModelDto model,string userId , bool IsReturn=false)
        {
            string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();
            using (SFAEntities ctx = new SFAEntities())
            {
                var custs = ctx.Customers.Where(i => i.IsActive && i.SalesRepId == userId).Select(o=>o.Id);

                var predicate = PredicateBuilder.True<SalesOrder>();

                if (IsReturn)
                {
                    predicate = predicate.And(Item => Item.IsReturn == IsReturn);
                }
                else
                {
                    predicate = predicate.And(Item => Item.IsReturn == null | Item.IsReturn == false);
                }


                if (!string.IsNullOrEmpty(model.CustomerName))
                {
                    predicate = predicate.And(Item => Item.Customer.ShopName == model.CustomerName);
                }
                if (!string.IsNullOrEmpty(model.OrderNumber))
                {
                    predicate = predicate.And(Item => Item.SalesNumber.Contains(model.OrderNumber));
                }
                if (model.OrderId>0)
                {
                    predicate = predicate.And(Item => Item.Id == model.OrderId);
                }

                predicate = predicate.And(Item => custs.Contains( Item.CustomerId) || Item.CreatedBy==userId || Item.AssignedTo==userId);



                var salesOrderDtoList = new List<SalesOrderDto>();
                List<SalesOrder> salesOrders = new List<SalesOrder>();

               

                salesOrders = ctx.SalesOrders.Where(predicate).ToList();
                foreach (var item in salesOrders)
                {


                    MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                    {
                        cfg.CreateMap<SalesDetial, SalesDetialDto>().ForMember(x => x.ItemName,
                            i => i.MapFrom(o => o.Item.Name));

                        cfg.CreateMap<SalesDetial, SalesDetialDto>().ForMember(x => x.ImagePath,
                          i => i.MapFrom(o => imageBaseUrl + o.Item.ImagePath));


                    });

                    var details = MyMapper.MappList<SalesDetial, SalesDetialDto>(item.SalesDetials, mapperConfig);

                    List<SalesDetialDto> detailsModel = new List<SalesDetialDto>();
                    var detalisList = details.Where(i => i.ParentItemId == null);
                    foreach (var itm in detalisList)
                    {

                        if (itm.IsBundleItem)
                        {
                            itm.IsBundle = true;
                            itm.Childs = details.Where(i => i.ParentItemId == itm.ItemId).ToList();
                        }
                        detailsModel.Add(itm);

                    }

                    var salesOrderDto = new SalesOrderDto()
                    {
                        Id = item.Id,
                        CustomerId = item.CustomerId,
                        CreatedDate = item.CreatedDate,
                        PartnerId = item.PartnerId,
                        CustomerName = item.Customer.ShopName,
                        CustomerComment=item.Customer.Comment,
                        PartnerName = item.Partner.Name,
                        SalesNumber = item.SalesNumber,
                        StatusName = item.SalesStatus.Name,
                        CustomerLocation = item.Customer.Location,
                        CustomerAddress = item.Customer.Address,
                        CustomerPhone = item.Customer.Mobile,
                        Total = item.Total,
                        DeliveryStatuName = item.SalesStatus.Name,
                        DeliveryDate = item.DeliveryDate,
                        DeliveryNote = item.DeliveryNote,
                        DeliveryReasonName = item.DeliveryNote,
                        IntegrationNumber = item.IntegrationNumber,
                        SalesDetials = detailsModel
                    };
                    salesOrderDtoList.Add(salesOrderDto);
                }
                salesOrderDtoList = salesOrderDtoList.OrderByDescending(i => i.CreatedDate).ToList();
                return salesOrderDtoList;

                //MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                //{
                //    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.CustomerName,
                //        i => i.MapFrom(o => o.Customer.ShopName));

                //    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.PartnerName,
                //      i => i.MapFrom(o => o.Partner.Name));

                //    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.DeliveryStatuName,
                //      i => i.MapFrom(o => o.DeliveryStatus.Value));

                //    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.StatusName,
                //      i => i.MapFrom(o => o.SalesStatus.Name));
                //});
                //return MyMapper.MappList<SalesOrder, SalesOrderDto>(salesOrders, mapperConfig);
            }

        }


        public static SalesOrderDto GetSalesOrdersByNumber(string SalesNumber)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var salesOrder = ctx.SalesOrders.FirstOrDefault(salesorder => salesorder.SalesNumber == SalesNumber);
                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.CustomerName,
                        i => i.MapFrom(o => o.Customer.ShopName));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.PartnerName,
                      i => i.MapFrom(o => o.Partner.Name));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.DeliveryStatuName,
                      i => i.MapFrom(o => o.DeliveryStatus.Value));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.StatusName,
                      i => i.MapFrom(o => o.SalesStatus.Name));
                });
                return MyMapper.Map<SalesOrder, SalesOrderDto>(salesOrder, mapperConfig);
            }

        }

        public static IEnumerable<SalesOrderDto> GetSalesOrdersBySalesNumber(string SalesNumber)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var salesOrders = ctx.SalesOrders.Where(salesorder => salesorder.PartnerId == SalesNumber).ToList();
                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.CustomerName,
                        i => i.MapFrom(o => o.Customer.ShopName));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.PartnerName,
                      i => i.MapFrom(o => o.Partner.Name));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.DeliveryStatuName,
                      i => i.MapFrom(o => o.DeliveryStatus.Value));

                    cfg.CreateMap<SalesOrder, SalesOrderDto>().ForMember(x => x.StatusName,
                      i => i.MapFrom(o => o.SalesStatus.Name));
                });
                return MyMapper.MappList<SalesOrder, SalesOrderDto>(salesOrders, mapperConfig);
            }

        }
        public static bool UpdateSalesOrderDiscount(int SalesId)
        {

            var salesOrder = new SalesOrder();
            var salesDetialList = new List<SalesDetial>();

            using (SFAEntities ctx = new SFAEntities())
            {
                salesOrder = ctx.SalesOrders.Where(s => s.Id == SalesId).FirstOrDefault();
                foreach (var bundle in salesOrder.SalesDetials.Where(i => i.IsBundleItem))
                {
                    var bundlesPrice = bundle.Qty * bundle.Price;
                    var childsPrice = salesOrder.SalesDetials.Where(i => i.ParentItemId == bundle.ItemId).Sum(o => (o.Qty * o.Price));
                    // - (o.Discount.HasValue ? o.Discount.Value : 0));
                    var bundleDiscount = childsPrice - bundlesPrice;
                    salesOrder.Discount = salesOrder.Discount.HasValue ? salesOrder.Discount.Value : 0 + bundleDiscount;

                    foreach (var BundleItem in salesOrder.SalesDetials.Where(i => i.ParentItemId == bundle.ItemId))
                    {

                        if (bundleDiscount > 0)
                            BundleItem.Discount = BundleItem.Total / childsPrice * (bundleDiscount);
                    }
                }

                try
                {
                    ctx.SaveChanges();

                }
                catch (Exception ex)
                {

                    return false;
                }
                return true;

            }
        }

        //public static bool UpdateSalesOrderLineDiscount(int SalesId)
        //{

        //    var salesOrder = new SalesOrder();
        //    var salesDetialList = new List<SalesDetial>();

        //    using (SFAEntities ctx = new SFAEntities())
        //    {
        //        salesOrder = ctx.SalesOrders.Where(s => s.Id == SalesId).FirstOrDefault();
        //        foreach (var NonBundleItem in salesOrder.SalesDetials.Where(i => string.IsNullOrEmpty(i.ParentItemId) && !i.IsBundleItem))
        //        {
        //            NonBundleItem.Discount = ItemDiscountManager.GetItemDiscount(NonBundleItem.ItemId, NonBundleItem.Qty);
        //            salesOrder.Discount = salesOrder.Discount.HasValue ? salesOrder.Discount.Value + NonBundleItem.Discount : 0 + NonBundleItem.Discount;
                    
        //        }

        //        try
        //        {
        //            ctx.SaveChanges();

        //        }
        //        catch (Exception ex)
        //        {

        //            return false;
        //        }
        //        return true;

        //    }
        //}
        public static CreateSalesOrderDto AddSalesOrder(CreateSalesOrderDto createSalesOrderDto,string partnerId,string userId)
        {


            RequestLog log = new RequestLog();
            log.CreatedBy = userId;
            log.Request = Newtonsoft.Json.JsonConvert.SerializeObject(createSalesOrderDto);
            log.Time = DateTime.Now;
            log.Source = "Add Sales Order";
            
            using (SFAEntities ctx=new SFAEntities())
            {
                ctx.RequestLogs.Add(log);
                ctx.SaveChanges();
            }


            var salesOrder = new SalesOrder();
            var salesDetialList = new List<SalesDetial>();
           
            salesOrder.CustomerId = createSalesOrderDto.CustomerId;
            salesOrder.CreatedBy = userId;
            salesOrder.CreatedDate = DateTime.Now;
            salesOrder.SalesNumber = Guid.NewGuid().ToString();
            salesOrder.DeliveryDate = createSalesOrderDto.DeliveryDate;
            salesOrder.DeliveryNote = createSalesOrderDto.DeliveryNote;
            salesOrder.DeliveryReasonId = createSalesOrderDto.DeliveryReasonId;
            salesOrder.DeliveryStatus = createSalesOrderDto.DeliveryStatus;
            //salesOrder.IntegrationNumber = createSalesOrderDto.IntegrationNumber;
            // to be set by loged in user Partner
            salesOrder.PartnerId = partnerId;//createSalesOrderDto.PartnerId;
            salesOrder.StausId = 17;
            //salesOrder.SalesNumber = createSalesOrderDto.SalesNumber;
            salesOrder.Total = createSalesOrderDto.Total;


            using (SFAEntities ctx = new SFAEntities())
            {

                    //ctx.RequestLogs.Add(log);
                    //ctx.SaveChanges();
               
                foreach (var item in createSalesOrderDto.SalesDetials)
                {
                    var itemObj = ctx.Items.Find(item.ItemId);
                    int qty = item.Qty;

                    if (item.ParentItemId != null)
                    {
                        var parentItem = createSalesOrderDto.SalesDetials.FirstOrDefault(i => i.ItemId == item.ParentItemId);
                        qty = parentItem.Qty * item.Qty;
                    }
                    //if (itemObj.IsBundle)
                    //{
                    //    var salesDetial = new SalesDetial();
                    //    salesDetial.Cost = item.Cost;
                    //    salesDetial.ItemId = item.ItemId;
                    //    salesDetial.Price = item.Price;
                    //    salesDetial.Serials = item.Serials;
                    //    salesDetial.Total = item.Total;
                    //    salesDetial.Qty = item.Qty;
                    //    salesDetial.IsBundleItem = true;
                    //    salesDetialList.Add(salesDetial);

                    //    var bundles = ctx.BundelItems.Where(i => i.BundleCode == item.ItemId).ToList();
                    //    var salesBundle = bundles.ConvertAll(i => new SalesDetial()
                    //    {
                    //        ItemId = i.ItemCode,
                    //        Cost = i.Item1.Cost,
                    //        Price = i.Item1.Price.HasValue ? i.Item1.Price.Value : 0,
                    //        Serials = "",
                    //        Qty = i.Qty,
                    //        Total = i.Qty * (i.Item1.Price.HasValue ? i.Item1.Price.Value : 0),
                    //        ParentItemId = item.ItemId

                    //    });


                    //}
                    //else 
                    if (itemObj.DiscountValue.HasValue && itemObj.DiscountValue.Value > 0)
                    {
                        var salesDetial = new SalesDetial();
                        salesDetial.Cost = item.Cost;
                        salesDetial.ItemId = item.ItemId;
                        salesDetial.Price = itemObj.Price.Value;
                        salesDetial.Discount = itemObj.DiscountValue.Value * item.Qty;
                        salesDetial.Serials = item.Serials;
                        salesDetial.Total = qty* itemObj.Price.Value;
                        salesDetial.Qty = qty;
                        salesDetial.ParentItemId = item.ParentItemId;
                        salesDetial.IsBundleItem = itemObj.IsBundle;
                        salesDetialList.Add(salesDetial);

                    }
                    else if (itemObj.DiscountPercentage.HasValue && itemObj.DiscountPercentage.Value > 0)
                    {
                        var dis = (Convert.ToDecimal(itemObj.DiscountPercentage) / 100m) * itemObj.Price;

                        // itemDetailsDto.Price = itemDetailsDto.Price - mul;
                        var salesDetial = new SalesDetial();
                        salesDetial.Cost = item.Cost;
                        salesDetial.ItemId = item.ItemId;
                        salesDetial.Price = itemObj.Price.Value;
                        salesDetial.Discount = dis*item.Qty;
                        salesDetial.Serials = item.Serials;
                        salesDetial.Total = qty * itemObj.Price.Value;
                        salesDetial.Qty = qty;
                        salesDetial.ParentItemId = item.ParentItemId;
                        salesDetial.IsBundleItem = itemObj.IsBundle;
                        
                        salesDetialList.Add(salesDetial);
                    }
                    else
                    {
                        

                        var salesDetial = new SalesDetial();
                        salesDetial.Cost = item.Cost;
                        salesDetial.ItemId = item.ItemId;
                        salesDetial.Price = item.Price;
                        //salesDetial.Discount = itemObj.DiscountValue.Value;
                        salesDetial.Serials = item.Serials;
                        salesDetial.Total = qty * itemObj.Price.Value;
                        salesDetial.Qty =  qty;
                        salesDetial.ParentItemId = item.ParentItemId;
                        salesDetial.IsBundleItem = itemObj.IsBundle;
                        salesDetialList.Add(salesDetial);

                    }

                    //var salesDetial = new SalesDetial();
                    //salesDetial.Cost = item.Cost;
                    //salesDetial.ItemId = item.ItemId;
                    //salesDetial.Price = item.Price;
                    //salesDetial.Serials = item.Serials;
                    //salesDetial.Total = item.Total;
                    //salesDetial.Qty = item.Qty;
                    //salesDetialList.Add(salesDetial);

                }
                salesOrder.SalesDetials = salesDetialList;

                salesOrder.Total= salesDetialList.Where(i => i.ParentItemId == null).Sum(o => (o.Qty * o.Price) - (o.Discount.HasValue ? o.Discount.Value : 0));
                //var bundlesPrice = salesDetialList.Where(i => i.IsBundleItem).Sum(i => (i.Qty * i.Price));
                //var childsPrice= salesDetialList.Where(i => i.ParentItemId !=null).Sum(o => (o.Qty * o.Price) - (o.Discount.HasValue ? o.Discount.Value : 0));

                //if (bundlesPrice>0)
                //{
                //    salesOrder.Charges = bundlesPrice - childsPrice;
                //}


            // Check bundle discount
                foreach (var bundle in salesOrder.SalesDetials.Where(i => i.IsBundleItem))
                {
                    var bundlesPrice = bundle.Qty * bundle.Price;
                    var childsPrice = salesOrder.SalesDetials.Where(i => i.ParentItemId == bundle.ItemId).Sum(o => (o.Qty * o.Price) - (o.Discount.HasValue ? o.Discount.Value : 0));
                    var bundleDiscount = childsPrice - bundlesPrice;
                    salesOrder.Discount = salesOrder.Discount.HasValue ? salesOrder.Discount.Value + bundleDiscount : 0 + bundleDiscount;

                    foreach (var BundleItem in salesOrder.SalesDetials.Where(i => i.ParentItemId == bundle.ItemId))
                    {

                        if (bundleDiscount > 0)
                        {
                            BundleItem.Discount = BundleItem.Total / childsPrice * (bundleDiscount);
                            
                        }
                    }
                }

                // Check line discount
                foreach (var NonBundleItem in salesOrder.SalesDetials.Where(i => string.IsNullOrEmpty(i.ParentItemId) && !i.IsBundleItem ))
                {
                    NonBundleItem.Discount =  ItemDiscountManager.GetItemDiscount(NonBundleItem.ItemId,NonBundleItem.Qty);
                    salesOrder.Discount = salesOrder.Discount.HasValue ? salesOrder.Discount.Value + NonBundleItem.Discount : 0 + NonBundleItem.Discount;
                    
                }
                salesOrder.Total = salesDetialList.Where(i => i.ParentItemId == null).Sum(o => (o.Qty * o.Price) - (o.Discount.HasValue ? o.Discount.Value : 0));
                //Update Discount Header
                salesOrder.Discount = salesDetialList.Where(i => i.ParentItemId == null).Sum(o => (o.Discount.HasValue ? o.Discount.Value : 0));

            

                using (DbContextTransaction transaction = ctx.Database.BeginTransaction())
                {
                    try
                    {
                        Customer cust = null;
                        decimal custBalance = 0;

                       

                        if (createSalesOrderDto.CouponId.HasValue && createSalesOrderDto.CouponId.Value > 0)
                        {
                            var coupon = ctx.Coupons.FirstOrDefault(i => i.Id == createSalesOrderDto.CouponId.Value && i.CustomerId == createSalesOrderDto.CustomerId && !i.IsSetteled);
                            if (coupon != null)
                            {
                                salesOrder.CouponId = createSalesOrderDto.CouponId.Value;
                                salesOrder.CopounDiscount = coupon.Amount;

                            }
                        }

                     

                                

                      

                        ctx.SalesOrders.Add(salesOrder);
                        ctx.SaveChanges();

                        var totalAfterDiscout = salesOrder.Total - salesOrder.Discount - (salesOrder.CopounDiscount.HasValue?salesOrder.CopounDiscount.Value:0);

                        if (createSalesOrderDto.UseBalance)
                        {
                            cust = ctx.Customers.Find(salesOrder.CustomerId);

                            if (cust != null)
                            {
                                custBalance = cust.Balance.HasValue ? cust.Balance.Value : 0;
                            }

                            if (custBalance < totalAfterDiscout)
                            {

                                createSalesOrderDto.IsSuccess = false;
                                createSalesOrderDto.Message = "No Balance";
                                transaction.Commit();
                                return createSalesOrderDto;
                            }

                            salesOrder.Balance = totalAfterDiscout;

                            CustomerTransaction trans = new CustomerTransaction()
                            {
                                Amount = custBalance * -1,
                                CustomerId=createSalesOrderDto.CustomerId,
                                CreatedDate=DateTime.Now,
                                CreatedBy=userId,
                                Ref=salesOrder.Id.ToString(),
                                //TransactionType= (int)CustomerTransactionTypesEnum.Invoice
                                TransactionType= 1
                            };

                           
                            ctx.CustomerTransactions.Add(trans);
                            ctx.SaveChanges();

                            cust.Balance = cust.Balance - totalAfterDiscout;
                            ctx.SaveChanges();


                        }


                        int? result = ctx.ReserveStock(salesOrder.Id, userId).FirstOrDefault();

                        if (!result.HasValue || result.Value==0)
                        {
                            transaction.Rollback();
                            createSalesOrderDto.IsSuccess = false;
                            createSalesOrderDto.Message = "No stock available";
                        }
                        else
                        {
                            var sales = ctx.SalesOrders.Find(salesOrder.Id);
                            sales.SalesNumber = "SO-" + salesOrder.Id.ToString();
                            ctx.SaveChanges();

                            createSalesOrderDto.Id = salesOrder.Id;
                            createSalesOrderDto.PartnerId = salesOrder.PartnerId;

                            transaction.Commit();
                            createSalesOrderDto.IsSuccess = true;
                            createSalesOrderDto.Message = string.Empty;
                        }

                       
                        return createSalesOrderDto;

                        
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }


                

            }
               
        }

        public static bool AcceptSalesOrder(int salesOrderId, string userId)
        {

            AddWorkflowActionModel model = new AddWorkflowActionModel()
            {
              
                OrderId = salesOrderId,
                UserId = userId

            };


           // ApplicationUser user = UserManager.FindById(userId);

          
          

            //model.ActionId = (int)SalesOrderWorkflowActionEnum.AcceptOrder;
            bool valid =  SalesOrderWorkfowManager.ValidateAction(model.OrderId, model.ActionId);
            model.UserId = userId;
            if (valid)
            {
                valid =  SalesOrderWorkfowManager.AddAction(model);
            }

            return valid;


        }


        public static bool RejectSalesOrder(int salesOrderId, string userId)
        {

            AddWorkflowActionModel model = new AddWorkflowActionModel()
            {

                OrderId = salesOrderId,
                UserId = userId

            };


            // ApplicationUser user = UserManager.FindById(userId);




            //model.ActionId = (int)SalesOrderWorkflowActionEnum.RejectOrder;
            bool valid = SalesOrderWorkfowManager.ValidateAction(model.OrderId, model.ActionId);
            model.UserId = userId;
            if (valid)
            {
                valid = SalesOrderWorkfowManager.AddAction(model);
            }

            if (valid)
            {
                using (SFAEntities ctx=new SFAEntities())
                {
                    ctx.CancelReserveStock(salesOrderId, userId);
                }
               
            }

            return valid;


        }


        public static bool AssignSalesOrder(AssignOrderDto assignOrderDto)
        {
            try
            {
                using (SFAEntities ctx = new SFAEntities())
                {
                    var orderInDb = ctx.SalesOrders.FirstOrDefault(order => order.Id == assignOrderDto.OrderID);
                    orderInDb.AssignedTo = assignOrderDto.UserId;
                    orderInDb.PlannedDeliverydate = assignOrderDto.PlannedDeliverydate;
                    ctx.SaveChanges();
                }
                return true;
            }
            catch 
            {

                return false;
            }
         
        }

        public static bool CancelOrder(int orderId,string userId)
        {
            try
            {
                using (SFAEntities ctx = new SFAEntities())
                {
                    var orderInDb = ctx.SalesOrders.FirstOrDefault(order => order.Id == orderId);

                    bool valid = SalesOrderWorkfowManager.ValidateAction(orderId, (int)SalesOrderWorkflowActionEnum.CancelOrder);

                    if (valid)
                    {
                        AddWorkflowActionModel model = new AddWorkflowActionModel()
                        {
                            ActionId = (int)SalesOrderWorkflowActionEnum.CancelOrder,
                            OrderId = orderId,
                            UserId = userId,

                        };
                        valid = SalesOrderWorkfowManager.AddAction(model);

                        if (valid)
                        {
                            ctx.CancelReserveStock(orderId, userId);
                        }
                    }

                    return valid;
                }
               
            }
            catch
            {

                return false;
            }

        }

        public static bool ReturnOrder(int orderId, string userId)
        {
            try
            {
                using (SFAEntities ctx = new SFAEntities())
                {
                    var orderInDb = ctx.SalesOrders.FirstOrDefault(order => order.Id == orderId);

                    bool valid = SalesOrderWorkfowManager.ValidateAction(orderId, (int)SalesOrderWorkflowActionEnum.ReturnOrder);

                    if (valid)
                    {
                        AddWorkflowActionModel model = new AddWorkflowActionModel()
                        {
                            ActionId = (int)SalesOrderWorkflowActionEnum.ReturnOrder,
                            OrderId = orderId,
                            UserId = userId,

                        };
                        valid = SalesOrderWorkfowManager.AddAction(model);

                        if (valid)
                        {
                            ctx.CancelReserveStock(orderId, userId);
                        }
                    }

                    return valid;
                }

            }
            catch
            {

                return false;
            }

        }

        public static bool ReturnInvoice(int orderId, string userId)
        {
           
                using (SFAEntities ctx = new SFAEntities())
                {
                    var orderInDb = ctx.SalesOrders.FirstOrDefault(order => order.Id == orderId);

                    bool valid = SalesOrderWorkfowManager.ValidateAction(orderId, (int)SalesOrderWorkflowActionEnum.ReturnInvoice);

                    if (valid)
                    {
                        AddWorkflowActionModel model = new AddWorkflowActionModel()
                        {
                            ActionId = (int)SalesOrderWorkflowActionEnum.ReturnInvoice,
                            OrderId = orderId,
                            UserId = userId,

                        };

                            using (TransactionScope scope = new TransactionScope())
                            {
                                try
                                {

                                foreach (var item in orderInDb.SalesDetials.Where(o=>!o.IsBundleItem))
                                    {
                                        WarehouseManager.WarehouseTransactionInsert(new WarehouseTransaction
                                        {
                                            ItemCode = item.ItemId,
                                            WarehouseCode = orderInDb.Partner.Warehouse.Code,
                                            Qty = int.Parse(item.Qty.ToString()) ,
                                            CreatedBy = userId,
                                            TypeCode = "7",
                                            OnhandQty = 0,
                                            Ref = orderInDb.SalesNumber,
                                            CreatedDate = DateTime.Now

                                        });
                                    }

                              valid=  SalesOrderWorkfowManager.AddAction(model);

                            if (valid)
                                scope.Complete();
                            else
                                scope.Dispose();
                                }
                                catch (Exception ex)
                                {
                                    scope.Dispose();
                                valid = false;
                                    
                                }
                            }

                        }
                return valid;
                    }
        }

        public static IEnumerable<SalesOrder> SearchSalesOrderPortal(SearchSalesOrderDto searchSalesOrderDto , bool IsReturn = false)
        {

            using (SFAEntities ctx = new SFAEntities())
            {
                var user = ctx.AspNetUsers.FirstOrDefault(u => u.Id == searchSalesOrderDto.UserId);
                var partnerSalesReps = ctx.AspNetUsers.Where(u => u.PartnerId == user.PartnerId).Select(u => u.Id).ToList();
               // var predicate = PredicateBuilder.True<SalesOrder>();
                IQueryable<SalesOrder> predicate = ctx.Set<SalesOrder>();

                predicate = predicate.Where(s => s.IsReturn == IsReturn);


                if (searchSalesOrderDto.StatuId.HasValue)
                {
                    predicate = predicate.Where(s => s.StausId == searchSalesOrderDto.StatuId.Value);
                   
                }
                if (!string.IsNullOrEmpty(searchSalesOrderDto.PartnerId))
                {
                    predicate = predicate.Where(s => s.PartnerId == searchSalesOrderDto.PartnerId);

                }
                if (!string.IsNullOrEmpty(searchSalesOrderDto.SONumber))
                {
                    predicate = predicate.Where(s => s.SalesNumber.Contains(searchSalesOrderDto.SONumber));

                }
                else
                {
                    if (user.IsFullAccess == false)
                    {
                        predicate = predicate.Where(s => s.PartnerId == user.PartnerId);
                    }
                }
                if (!string.IsNullOrEmpty(searchSalesOrderDto.SalesRepId))
                {
                    predicate = predicate.Where(s => s.AssignedTo == searchSalesOrderDto.SalesRepId);

                }
                else
                {
                    if (user.IsFullAccess == false)
                    {
                        predicate = predicate.Where(s => partnerSalesReps.Contains(s.CreatedBy));
                    }
                }
                if (!string.IsNullOrEmpty(searchSalesOrderDto.FromDate) && !string.IsNullOrEmpty(searchSalesOrderDto.Todate))
                {
                    DateTime dtFrom = Convert.ToDateTime(searchSalesOrderDto.FromDate);
                    DateTime dtto = Convert.ToDateTime(searchSalesOrderDto.Todate);
                    predicate = predicate.Where(s => DbFunctions.TruncateTime(s.CreatedDate) >= DbFunctions.TruncateTime(dtFrom)
                                           && DbFunctions.TruncateTime(s.CreatedDate) <= DbFunctions.TruncateTime(dtto));
                    
                }
                var salesOrders = predicate.Include(o => o.SalesStatus).Include(o => o.Customer).Include(o => o.Partner)
                    .Include(o => o.AspNetUser1).Include(o => o.AspNetUser).Include(o => o.Customer.CustomerType).ToList();
                //foreach (var _order in salesOrders)
                //{
                //    try
                //    {
                //        if (_order.DeliveryDate==null)
                //        _order.DeliveryDate = ctx.ActionsLogs.FirstOrDefault(o => o.OrderId == _order.Id && o.TargetStatusId == (int)SalesOrderStatusEnum.Delivered).Date;
                //    }
                //    catch 
                //    {

                       
                //    }
                    
                //}

                return salesOrders;
            }

        }
        public static IEnumerable<SalesOrder> SearchSalesOrderPortal2(SearchSalesOrderDto searchSalesOrderDto)
        {

            using (SFAEntities ctx = new SFAEntities())
            {
                ctx.Database.CommandTimeout = 200;
                var user = ctx.AspNetUsers.FirstOrDefault(u => u.Id == searchSalesOrderDto.UserId);
                var partnerSalesReps = ctx.AspNetUsers.Where(u => u.PartnerId == user.PartnerId).Select(u => u.Id).ToList();
                var predicate = PredicateBuilder.True<SalesOrder>();
                if (searchSalesOrderDto.StatuId.HasValue)
                {
                    predicate = predicate.And(s => s.StausId == searchSalesOrderDto.StatuId.Value);

                }
                if (!string.IsNullOrEmpty(searchSalesOrderDto.PartnerId))
                {
                    predicate = predicate.And(s => s.PartnerId == searchSalesOrderDto.PartnerId);

                }
                if (!string.IsNullOrEmpty(searchSalesOrderDto.SONumber))
                {
                    predicate = predicate.And(s => s.SalesNumber.Contains(searchSalesOrderDto.SONumber));

                }
                else
                {
                    if (user.IsFullAccess == false)
                    {
                        predicate = predicate.And(s => s.PartnerId == user.PartnerId);
                    }
                }
                if (!string.IsNullOrEmpty(searchSalesOrderDto.SalesRepId))
                {
                    predicate = predicate.And(s => s.AssignedTo == searchSalesOrderDto.SalesRepId);

                }
                else
                {
                    if (user.IsFullAccess == false)
                    {
                        predicate = predicate.And(s => partnerSalesReps.Contains(s.AssignedTo));
                    }
                }
                if (!string.IsNullOrEmpty(searchSalesOrderDto.FromDate) && !string.IsNullOrEmpty(searchSalesOrderDto.Todate))
                {
                    DateTime dtFrom = Convert.ToDateTime(searchSalesOrderDto.FromDate);
                    DateTime dtto = Convert.ToDateTime(searchSalesOrderDto.Todate);
                    predicate = predicate.And(s => DbFunctions.TruncateTime(s.CreatedDate) >= DbFunctions.TruncateTime(dtFrom)
                                           && DbFunctions.TruncateTime(s.CreatedDate) <= DbFunctions.TruncateTime(dtto));

                }
                var salesOrders = ctx.SalesOrders.Where(predicate).Include(o => o.SalesStatus).Include(o => o.Customer).Include(o => o.Partner)
                    .Include(o => o.AspNetUser1).Include(o => o.AspNetUser).Include(o => o.Customer.CustomerType).ToList();
                //foreach (var _order in salesOrders)
                //{
                //    try
                //    {
                //        if (_order.DeliveryDate==null)
                //        _order.DeliveryDate = ctx.ActionsLogs.FirstOrDefault(o => o.OrderId == _order.Id && o.TargetStatusId == (int)SalesOrderStatusEnum.Delivered).Date;
                //    }
                //    catch 
                //    {


                //    }

                //}

                return salesOrders;
            }

        }

        public static IEnumerable<TemplateSalesOrderResultDto> TemplateSearchSalesOrderPortal(TemplateSalesOrderDto templateSalesOrderDto , bool IsReturn = false)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                ctx.Database.CommandTimeout = 200;
                var predicate = PredicateBuilder.True<SalesOrder>();

                predicate = predicate.And(s => s.IsReturn == IsReturn);

                if (!string.IsNullOrEmpty(templateSalesOrderDto.PartnerId))
                {
                    predicate = predicate.And(s => s.PartnerId == templateSalesOrderDto.PartnerId);

                }
                if (!string.IsNullOrEmpty(templateSalesOrderDto.Brandid))
                {
                    predicate = predicate.And(s => s.SalesDetials.Any(sd=>sd.Item.BrandId.Contains(templateSalesOrderDto.Brandid)));

                }
                if (!string.IsNullOrEmpty(templateSalesOrderDto.FromDate))
                {
                    DateTime dtFrom = Convert.ToDateTime(templateSalesOrderDto.FromDate);
                    DateTime dtto = Convert.ToDateTime(templateSalesOrderDto.Todate);
                    predicate = predicate.And(s => DbFunctions.TruncateTime(s.InvoiceDate) >= DbFunctions.TruncateTime(dtFrom)
                                           && DbFunctions.TruncateTime(s.InvoiceDate) <= DbFunctions.TruncateTime(dtto));

                }
                    //.Include(o => o.AspNetUser1).ToList();

                var salesOrders = ctx.SalesOrders.Where(predicate).Include(o => o.SalesStatus).Include(o => o.Customer).Include(o => o.Partner).Include(o => o.SalesStatus)
                    .Include(o => o.AspNetUser1).Include(o => o.SalesDetials).Include(o => o.Customer.CustomerType).ToList();

                var templateSalesOrderResultDtoList = new List<TemplateSalesOrderResultDto>();
                foreach (var _order in salesOrders)
                {
                    try
                    {
                        if (_order.DeliveryDate == null)
                            _order.DeliveryDate = ctx.ActionsLogs.FirstOrDefault(o => o.OrderId == _order.Id && o.TargetStatusId == (int)SalesOrderStatusEnum.Delivered).Date;
                    }
                    catch
                    {


                    }
                    foreach (var detilas in _order.SalesDetials)
                    {
                        var templateSalesOrderResultDto = new TemplateSalesOrderResultDto();
                        templateSalesOrderResultDto.Brand = detilas.Item.Brand.Name;
                        templateSalesOrderResultDto.InvoicedDate = _order.InvoiceDate is null ? "" : _order.InvoiceDate.ToString();
                        templateSalesOrderResultDto.ItemCode = detilas.Item.Code;
                        templateSalesOrderResultDto.ItemName = detilas.Item.Name;
                        templateSalesOrderResultDto.PartnerCode = _order.Partner.Code;
                        templateSalesOrderResultDto.PartnerName= _order.Partner.Name;
                        templateSalesOrderResultDto.Qty = detilas.Qty.ToString();
                        templateSalesOrderResultDto.Warehouse = _order.WarehouseCode is null ? "": _order.Warehouse.Name;
                        templateSalesOrderResultDto.Amount = detilas.Total is null ? 0 : detilas.Total.Value;
                        templateSalesOrderResultDto.CreatedDate = _order.CreatedDate.ToShortDateString();
                        templateSalesOrderResultDto.Status = _order.SalesStatus.Name;
                        templateSalesOrderResultDto.ItemPrice = detilas.Price;
                        templateSalesOrderResultDto.IsBundleItem = detilas.IsBundleItem;
                        templateSalesOrderResultDto.ParentBundle = detilas.ParentItemId;
                        templateSalesOrderResultDto.BundelCode = detilas.BundleCode;
                        templateSalesOrderResultDto.CustomerCode = _order.Customer.Code;
                        templateSalesOrderResultDto.CustomerName = _order.Customer.ShopName;
                        templateSalesOrderResultDto.DeliveryDate = _order.DeliveryDate is null ? "" : _order.DeliveryDate.Value.ToShortDateString();
                        templateSalesOrderResultDto.SalesOrderNumber = _order.SalesNumber;
                        templateSalesOrderResultDto.IntegrationNumber = _order.IntegrationNumber;
                        templateSalesOrderResultDto.Charges = _order.Charges is null ? 0 : _order.Charges.Value;
                        templateSalesOrderResultDto.ShopType = _order.Customer.CustomerType.Name;
                        templateSalesOrderResultDto.SalesRepId = _order.AssignedTo;
                        templateSalesOrderResultDtoList.Add(templateSalesOrderResultDto);
                    }

                }
               
                //var listDetails = new List<SalesDetial>();
                //foreach (var item in salesOrderDetails)
                //{
                //    listDetails.AddRange(item.SalesDetials); 
                //}
                //var templateSalesOrderResultDtoList = listDetails.GroupBy(x => new { x.SalesOrder, x.Item }).Select(g => new TemplateSalesOrderResultDto
                //{
                //    ItemCode = g.Key.Item is null? "": g.Key.Item.Code,
                //    Brand = g.Key.Item.Brand is null ? "" : g.Key.Item.Brand.Name,
                //    ItemName = g.Key.Item is null ? "" : g.Key.Item.Name,
                //    Qty = g.Key.SalesOrder.SalesDetials.Where(i => i.ItemId == g.Key.Item.Code).Sum(i => i.Qty).ToString(),
                //    InvoicedDate = g.Key.SalesOrder.InvoiceDate is null ? "" :  g.Key.SalesOrder.InvoiceDate.ToString() ,
                //    PartnerCode = g.Key.SalesOrder.Partner is null ? "" : g.Key.SalesOrder.Partner.Code,
                //    PartnerName = g.Key.SalesOrder.Partner is null ? "" : g.Key.SalesOrder.Partner.Name,
                //    Warehouse = g.Key.SalesOrder.Warehouse is null ? "" : g.Key.SalesOrder.Warehouse.Name

                //}).ToList();
                //var salesOrders = ctx.SalesOrders.Where(predicate).Include(o => o.SalesStatus).Include(o => o.Customer).Include(o => o.Partner)
                //  .Include(o => o.AspNetUser1).GroupBy(s => s.SalesDetials.Select(i => i.ItemId)).ToList();
                return templateSalesOrderResultDtoList.OrderBy(x=>x.ParentBundle);
            }

        }

        public static List<SalesOrderDashBoardDto> GetSalesPerUserAndMonth(string userId, int month=0)
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                if (month==0)
                {
                    month= DateTime.Now.Month;
                }

                int invoicedStatus = (int)SalesOrderStatusEnum.Invoiced;

                int integratedStatus = (int)SalesOrderStatusEnum.Integrated;

                var result = (from c in ctx.SalesDetials
                        where (c.SalesOrder.StausId == invoicedStatus
                         || c.SalesOrder.StausId==integratedStatus)
                        && c.SalesOrder.CreatedDate.Month==month
                        && c.SalesOrder.CreatedBy==userId
                        group c by c.Item.Brand.Id into j
                        select new
                        {
                            BrandId = j.Key,
                            Total = j.Sum(i => i.Total)
                        }).ToList();

                List<SalesOrderDashBoardDto> dashBoard = new List<SalesOrderDashBoardDto>();

                if (result.Count>0)
                {
                    string imageBaseUrl = ConfigurationManager.AppSettings["imageBaseUrl"].ToString();
                    foreach (var res in result)
                    {
                        var item = ctx.Brands.Find(res.BrandId);

                        SalesOrderDashBoardDto dto = new SalesOrderDashBoardDto()
                        {
                            Brand = item.Name,
                            BrandImage = imageBaseUrl+item.Icon,
                            TotalAmount = res.Total != null ? res.Total.Value : 0
                        };

                        dashBoard.Add(dto);
                    }

                    return dashBoard;
                }
                else
                {
                    return new List<SalesOrderDashBoardDto>();
                }
                
            }
        }

    }
}
