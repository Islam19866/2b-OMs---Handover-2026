using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Injaz.Ordering.BusinessLayer.Models;
using Injaz.Ordering.BusinessLayer.Managers;
using Injaz.Ordering.Context.DatabBases;
using Newtonsoft.Json;
using Injaz.Ordering.BusinessLayer.Dtos.Models;
using Injaz.Ordering.BusinessLayer.Dtos;
using RestSharp;
using Newtonsoft.Json.Linq;

namespace Injaz.Ordering.BusinessLayer.Integration
{
    public static class SalesManger
    {
    

        
        public static bool IntegrateSalesOrder(SalesOrder order , string BrandCode)
        {
            //IntegrationUrl
           // string SalesId = CreateSalesOrder(order,BrandCode);

           //bool Picked = PostSalesOrder(order, SalesId, BrandCode);
            return true;
        }

        public static bool PostSalesOrderOnERP(string userId, string mobileNumber, SalesOrder dto)
        {


            using (SFAEntities ctx = new SFAEntities())
            {

                RequestLog log = new RequestLog();

                try
                {

                    APIManger<SalePostResponse> man = new APIManger<SalePostResponse>();

                    List<ERPDetail> det = new List<ERPDetail>();
                    foreach (var item in dto.SalesDetials)
                    {
                        det.Add(new ERPDetail()
                        {
                            InventoryID = new InventoryID() { value = item.ItemId },
                            Quantity = new Quantity() { value = item.Qty },
                            UnitPrice = new UnitPrice() { value = item.Price },
                            WareHouseID = new Dtos.Models.WareHouseID() { value = "99" }

                            //DiscountAmount=new DiscountAmount() { value=item.}

                        });
                    }
                    SalesOrderERPModel model = new SalesOrderERPModel()
                    {

                        ClientName = new Dtos.Models.ClientName() { Value = mobileNumber },
                        Branch = new Branch() { value = "2" },
                        CustomerID = new Dtos.Models.CustomerID() { value = mobileNumber },
                        IsMagento = new IsMagento() { value = "true" },
                        Details = det,
                        Hold = new Hold() { value = true },
                        OrderType = new OrderType() { value = "IN" }


                    };


                    string body = JsonConvert.SerializeObject(model);


                    log.Time = DateTime.Now;
                    log.CreatedBy = userId;
                    log.Source = "Integration : Post ERP Sales (" + dto.SalesNumber + ")";
                    log.Request = JsonConvert.SerializeObject(model);
                    log.Response = "No Response yet";
                    log.Reference = dto.SalesNumber;



                    ctx.RequestLogs.Add(log);
                    ctx.SaveChanges();
                    IRestResponse result = man.SendRequest("entity/IntegrationMagentoAcumatica/1.0/Salesorder", Method.PUT, body);

                    if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        result = man.SendRequest("entity/IntegrationMagentoAcumatica/1.0/Salesorder", Method.PUT, body);
                    }

                    if (result.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        log.Response = result.Content;
                        log.Time = DateTime.Now;
                        ctx.SaveChanges();
                        return false;
                        
                    }

                    var ord = ctx.SalesOrders.Find(dto.Id);
                    JObject obj = JObject.Parse(result.Content);
                    var integratioNum = obj["OrderNbr"]["value"].ToString();

                    //SalePostResponse resp = JsonConvert.DeserializeObject<SalePostResponse>(result.Content);

                    ord.IntegrationNumber = integratioNum;

                    ctx.SaveChanges();

                    log.Response = result.Content;

                    ctx.SaveChanges();

                    return true;




                }
                catch (Exception ex)
                {

                    log.Response = ex.Message + ex.InnerException != null ? ex.InnerException.Message : "";
                    ctx.SaveChanges();

                    //ExceptionLog exc = new ExceptionLog()
                    //{
                    //    Exception = ex.Message + ex.InnerException != null ? ex.InnerException.Message : "",
                    //    MethodName = "ERP Post Sales Order",
                    //    Time = DateTime.Now,
                    //    Notes = "",

                    //};

                    //ctx.ExceptionLogs.Add(exc);
                    //ctx.SaveChanges();
                    return false;
                }

            }
        }

        public static bool PostReturnOrderOnERP(string userId, string mobileNumber, SalesOrder dto, string ExternalInvoiceNum, SalesOrder originalOrder)
        {
            using (SFAEntities ctx = new SFAEntities())
            {      
                RequestLog log = new RequestLog();

                try
                {

                    APIManger<SalePostResponse> man = new APIManger<SalePostResponse>();

                    List<ReturnDetail> det = new List<ReturnDetail>();
                    foreach (var item in dto.SalesDetials)
                    {
                        det.Add(new ReturnDetail()
                        {
                            InventoryID = new InventoryID() { value = item.ItemId },
                            OrderQty = new OrderQty() { value = item.Qty },
                            InvoiceNbr = new InvoiceNbr() { value = ExternalInvoiceNum },
                            InvoiceLineNbr=new InvoiceLineNbr() { value=originalOrder.SalesDetials.Where(s=>s.ItemId==item.ItemId).FirstOrDefault().LineNum.Value.ToString()},
                           InvoiceType = new InvoiceType() { value = "INV" }

                        });
                    }
                    ReturnrderERPModel model = new ReturnrderERPModel()
                    {

                        ClientName = new Dtos.Models.ClientName() { Value = mobileNumber },
                        Branch = new Branch() { value = "2" },
                        CustomerID = new Dtos.Models.CustomerID() { value = mobileNumber },
                        IsMagento = new IsMagento() { value = "true" },
                        Details = det,
                        Hold = new Hold() { value = true },
                        OrderType = new OrderType() { value = "CM" }


                    };
                    string body = JsonConvert.SerializeObject(model);
                    log.Time = DateTime.Now;
                    log.CreatedBy = userId;
                    log.Source = "Integration : Post ERP Return (" + dto.SalesNumber + ")";
                    log.Request = JsonConvert.SerializeObject(model);
                    log.Response = "No Response yet";
                    log.Reference = dto.SalesNumber;



                    ctx.RequestLogs.Add(log);
                    ctx.SaveChanges();
                    IRestResponse result = man.SendRequest("entity/IntegrationMagentoAcumatica/1.0/Salesorder", Method.PUT, body);

                    if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        result = man.SendRequest("entity/IntegrationMagentoAcumatica/1.0/Salesorder", Method.PUT, body);
                    }

                    if (result.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        log.Response = result.Content;
                        log.Time = DateTime.Now;
                        ctx.SaveChanges();
                        return false;

                    }

                    var ord = ctx.SalesOrders.Find(dto.Id);
                    JObject obj = JObject.Parse(result.Content);
                    var integratioNum = obj["OrderNbr"]["value"].ToString();

                    //SalePostResponse resp = JsonConvert.DeserializeObject<SalePostResponse>(result.Content);

                    ord.IntegrationNumber = integratioNum;

                    ctx.SaveChanges();

                    log.Response = result.Content;

                    ctx.SaveChanges();

                    return true;




                }
                catch (Exception ex)
                {

                    log.Response = ex.Message + ex.InnerException != null ? ex.InnerException.Message : "";
                    ctx.SaveChanges();

                    //ExceptionLog exc = new ExceptionLog()
                    //{
                    //    Exception = ex.Message + ex.InnerException != null ? ex.InnerException.Message : "",
                    //    MethodName = "ERP Post Sales Order",
                    //    Time = DateTime.Now,
                    //    Notes = "",

                    //};

                    //ctx.ExceptionLogs.Add(exc);
                    //ctx.SaveChanges();
                    return false;
                }

            }
        }

        public static string GetExternalInvoiceNumber(string ExternalOrderId)
        {
            APIManger<GetInvoiceResponse> man = new APIManger<GetInvoiceResponse>();
            //string URL= https://2begypt.com/BestBuyEgypt/Odata/2B%20egypt/GetInvoice?$filter=OrderType eq 'IN' and OrderNbr eq '1225346' 
        

            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters.Add("$filter", string.Format("OrderType eq 'IN' and OrderNbr eq '{0}'", ExternalOrderId));
            parameters.Add("$select", string.Format("InvoiceNbr"));
            parameters.Add("$format", string.Format("json"));

            var  result = man.Get("https://2begypt.com/BestBuyEgypt/Odata/2B%20egypt/GetInvoice", null,parameters,null,false);

            //if (result. == System.Net.HttpStatusCode.Unauthorized)
            //{
            //    result = man.SendRequest("entity/IntegrationMagentoAcumatica/1.0/Salesorder", Method.PUT, body);
            //}

            //JObject obj = JObject.Parse(result.Content);
            //var integratioNum = obj["OrderNbr"]["value"].ToString();

            return result.value.FirstOrDefault().InvoiceNbr;
        }
    }
}
