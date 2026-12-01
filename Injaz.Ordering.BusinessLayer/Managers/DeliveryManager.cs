using AutoMapper;
using BusinessLayer.Utilities;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.BusinessLayer.Utilites;
using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Managers
{
    public static class DeliveryManager
    {

        public static IEnumerable<SalesOrderModelDto> GetAssignedOrders(string partnerId, string userId)
        {

            using (SFAEntities ctx = new SFAEntities())
            {
                //ctx.Configuration.ProxyCreationEnabled = false;
                var salesOrders = ctx.SalesOrders.Where(salesorder => salesorder.PartnerId == partnerId
                && salesorder.AssignedTo == userId).ToList();
                List<SalesOrderModelDto> lst = new List<SalesOrderModelDto>();

             

                foreach (SalesOrder item in salesOrders)
                {
                    var details = MyMapper.MappList<SalesDetial, SalesDetialDto>(item.SalesDetials);
                    SalesOrderModelDto header = new SalesOrderModelDto()
                    {
                        Id = item.Id,
                        CustomerId = item.CustomerId,
                        CreatedDate = item.CreatedDate,
                        PartnerId = item.PartnerId,
                        CustomerName = item.Customer.ShopName,
                        CustomerAddress = item.Customer.Address,
                        CustomerLocation = item.Customer.Location,
                        CustomerPhone = item.Customer.Mobile,
                        PartnerName = item.Partner.Name,
                        SalesNumber = item.SalesNumber,
                        StatusName = item.SalesStatus.Name,
                        Total = item.Total,
                        IntegrationNumber = item.IntegrationNumber,
                        SalesDetials = details.ToList()
                    };



                    lst.Add(header);

                }


                return lst;
            }
        }

        public static IEnumerable<SalesOrderModelDto> GetAssignedOrdersByStatus(string partnerId, string userId, int statusId,string url)
        {

            using (SFAEntities ctx = new SFAEntities())
            {
                //ctx.Configuration.ProxyCreationEnabled = false;
                var salesOrders = ctx.SalesOrders.Include(i=>i.Customer).Where(salesorder => salesorder.PartnerId == partnerId
                && salesorder.AssignedTo == userId && salesorder.StausId ==statusId).ToList();
                List<SalesOrderModelDto> lst = new List<SalesOrderModelDto>();
                
                foreach (SalesOrder item in salesOrders)
                {
                    MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                    {
                        cfg.CreateMap<SalesDetial, SalesDetialDto>().ForMember(x => x.ImagePath,
                            i => i.MapFrom(o => url+ o.Item.ImagePath));

                       
                    });

                    var details = MyMapper.MappList<SalesDetial, SalesDetialDto>(item.SalesDetials,mapperConfig);
                    List<SalesDetialDto> detailsModel = new List<SalesDetialDto>();
                    var parentDetails = details.Where(i => i.ParentItemId == null);
                    foreach (var itm in parentDetails)
                    {
                       
                        if (itm.IsBundleItem)
                        {
                            itm.IsBundle = true;
                             var childs=details.Where(i => i.ParentItemId == itm.ItemId);
                            itm.Childs = childs.ToList();
                            
                        }

                        detailsModel.Add(itm);
                    }

                    SalesOrderModelDto header = new SalesOrderModelDto()
                    {
                        Id = item.Id,
                        CustomerId = item.CustomerId,
                        CreatedDate = item.CreatedDate,
                        PartnerId = item.PartnerId,
                        CustomerName = item.Customer.ShopName,
                        CustomerAddress = item.Customer.Address,
                        CustomerLocation = item.Customer.Location,
                        CustomerPhone = item.Customer.Mobile,
                        CustomerComment=item.Customer.Comment,
                        PartnerName = item.Partner.Name,
                        SalesNumber = item.SalesNumber,
                        StatusName = item.SalesStatus.Name,
                        Total = item.Total,
                        IntegrationNumber = item.IntegrationNumber,
                        SalesDetials = detailsModel
                    };
                   
                   

                    lst.Add(header);
                   
                }


                return lst;
            }
        }

        public static IEnumerable<ActionReasonDto> GetDeliveryReasons()
        {

            using (SFAEntities ctx = new SFAEntities())
            {
                var reasons = ctx.ActionReasons.ToList();
                var res= MyMapper.MappList<ActionReason, ActionReasonDto>(reasons);


                return res;
            }
        }

        public static IEnumerable<OrderStatusCount> GetOrderStatistics(string userId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var statuses = ctx.SalesStatuses.Where(i => i.IsMobileStatus.HasValue && i.IsMobileStatus.Value);

                List<OrderStatusCount> countList = new List<OrderStatusCount>();
                foreach (var item in statuses)
                {
                    OrderStatusCount stCount = new OrderStatusCount()
                    {
                        StatusCount = ctx.SalesOrders.Count(i => i.StausId == item.Id && i.AssignedTo == userId),
                        StatusName=item.Name,
                        StatusId=item.Id
                        //StatusCount=
                    };

                    countList.Add(stCount);
                }

                var statusIds = statuses.Select(i => i.Id);
                OrderStatusCount totalCount = new OrderStatusCount()
                {
                    StatusCount = ctx.SalesOrders.Count(i => statusIds.Contains(i.StausId) && i.AssignedTo == userId),
                    StatusName = "Total",
                    StatusId = 0
                    //StatusCount=
                };

                countList.Add(totalCount);

                return countList;
            }
        }

        public static bool DeliverOrder(string userId, AddWorkflowActionModel model)
        {

            RequestLog log = new RequestLog()
            {
                CreatedBy = userId,
                Request = Newtonsoft.Json.JsonConvert.SerializeObject(model),
                Response = string.Empty,
                Source = "deliver Order",
                Time = DateTime.Now
            };

            using (SFAEntities ctx=new SFAEntities())
            {
                ctx.RequestLogs.Add(log);
                ctx.SaveChanges();
            }

            model.UserId = userId;
            int deliverAction = (int)SalesOrderWorkflowActionEnum.DeliverOrder;
            bool valid = SalesOrderWorkfowManager.ValidateAction(model.OrderId, deliverAction);
            

            model.ActionId = deliverAction;

            if (valid)
            {
                using (SFAEntities ctx=new SFAEntities())
                {
                    int? res=ctx.SaleStock(model.OrderId, userId).FirstOrDefault();

                    if (res.HasValue && res.Value>0 )
                    {
                        valid = SalesOrderWorkfowManager.AddAction(model);

                        try
                        {
                            var orderindb = ctx.SalesOrders.FirstOrDefault(o => o.Id == model.OrderId);
                            var partnerInDb = ctx.Partners.FirstOrDefault(p => p.Code == orderindb.PartnerId);
                            orderindb.DeliveryDate = DateTime.Now;
                            orderindb.DeliverNumber = ((partnerInDb.PrintDeliverSequence is null) ? 1 : partnerInDb.PrintDeliverSequence);
                            partnerInDb.PrintDeliverSequence = ((partnerInDb.PrintDeliverSequence is null) ? 1 : partnerInDb.PrintDeliverSequence) + 1;
                            ctx.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            return valid;
                        }
                        


                        return valid;
                    }

                    return false;
                }
                
            }

            return valid;
        }



    }
}
