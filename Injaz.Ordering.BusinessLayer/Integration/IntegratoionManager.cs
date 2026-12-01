using Injaz.Rest.Integration;
using Injaz.Rest.Integration.Models;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.BusinessLayer.Managers;
using Injaz.Ordering.BusinessLayer.Utilites;
using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestSharp;
using System.Net;
using System.Net.Http;
using Newtonsoft.Json;

namespace Injaz.Ordering.BusinessLayer.Integration
{
    public static class IntegratoionManager
    {
        public static void AddERPClient(Customer customer, string UserId)
        {

            ClientERP clientERP = new ClientERP();
            clientERP.CustomerName = new CustomerName { value = customer.ShopName };
            clientERP.address = new Address { value = customer.Address };
            clientERP.Mobile = new Mobile { value = customer.Mobile };
            clientERP.Gender = new Gender { value = "Male" };
            string jsonString = JsonConvert.SerializeObject(clientERP);
            APIManger<ClientERP> aPIManger = new APIManger<ClientERP>();
            string APIHost = MyConfigManager.GetIntegrationURL("intERPAddClient");
            aPIManger.Put(APIHost, null, jsonString,customer.Id.ToString(), UserId);
        }
        public static void AddERPCustomer(Customer customer, string UserId)
        {
            
            CustomerERP customerERP = new CustomerERP();
            customerERP.CustomerName = new CustomerNameERP { value = customer.ShopName };
            customerERP.CustomerID = new CustomerID { value = customer.Mobile };
            customerERP.clientName = new ClientName { value = customer.Mobile };
            customerERP.WareHouseID = new WareHouseID { value = "99" };
            customerERP.Status = new Status { value = "Active" };
            customerERP.priceClassID = new priceClassID { value = "004" };
            string jsonString = JsonConvert.SerializeObject(customerERP);
            APIManger<CustomerERP> aPIManger = new APIManger<CustomerERP>();
            string APIHost = MyConfigManager.GetIntegrationURL("intERPAddCustomer");
            aPIManger.Put(APIHost, null, jsonString ,customer.Id.ToString(), UserId);

        }

        public static OrderERP ERPGetOrderStatus(string orderId)
        {
            string url = string.Format("http://app.2bcart.com/BestBuyEgypt-test/entity/crm/1.0/Soorders?$filter=OrderNbr eq '{0}'  &$select=Status", orderId);
            APIManger<OrderERP> aPIManger = new APIManger<OrderERP>();
            OrderERP orderERP = aPIManger.Get(url, null, null, null);
            return orderERP;
        }
        public static ItemDetails MagentoGetItemsDetailsSKU(string SKU, int language)
        {
            string url = string.Format("https://2b.com.eg/mobikulhttp/catalog/productDetailsData?storeId={0}&productSku={1}", language.ToString(), SKU);
            APIManger<ItemDetails> aPIManger = new APIManger<ItemDetails>();
            ItemDetails itemDetails = aPIManger.Get(url, null, null, null);
            return itemDetails;
        }

        public static ItemsMagento MagentoGetItemsDetailsList(int language, int pageNumber)
        {
            string url = string.Format("https://2b.com.eg/mobikulhttp/catalog/AllProductCollection?storeId={0}&pageNumber={1}", language.ToString(), pageNumber.ToString());
            APIManger<ItemsMagento> aPIManger = new APIManger<ItemsMagento>();
            ItemsMagento itemsMagento = aPIManger.Get(url, null, null, null);
       
            return itemsMagento;
        }
   
        public static void UpdateMagentoItems(int language, string userId, int pageNumber = 1)
        {
           
            ItemsMagento itemsMagento = MagentoGetItemsDetailsList(language, pageNumber);

            if (itemsMagento.success & itemsMagento.AllProductsList.Count > 1)
            {
                ItemManager.UpdateItemsfromMagento(itemsMagento.AllProductsList, userId, language, pageNumber);
              
                pageNumber++;
                UpdateMagentoItems(language, userId, pageNumber);

            }
            //ItemManager.UpdateItemsfromMagento(itemsMagento.AllProductsList, userId, language, pageNumber);

        }
        public static void UpdateMagentoItemsBySKU(int language, string userId)
        {
            List<Item> items = ItemManager.GetAllActiveItems();
            foreach (var item in items)
            {
                ItemDetails itemDetails = MagentoGetItemsDetailsSKU(item.Code, language);

                if (itemDetails.success)
                {
                    ItemManager.UpdateItemfromMagentoBySKU(itemDetails, userId, language);
                }

            }
        } 

        public static void IntegrateOrder(int ID, string UserId)
        {
            using (SFAEntities db = new SFAEntities())
            {
                AddWorkflowActionModel action = new AddWorkflowActionModel()
                {
                    ActionId = (int)SalesOrderWorkflowActionEnum.IntegrateOrder,

                    OrderId = ID
                };

                bool isValid = SalesOrderWorkfowManager.ValidateAction(action.OrderId, action.ActionId);


                if (isValid)
                {


                    var orderindb = db.SalesOrders.FirstOrDefault(o => o.Id == ID);
                    var partnerInDb = db.Partners.FirstOrDefault(p => p.Code == orderindb.PartnerId);
                    orderindb.InvoiceDate = DateTime.Now;
                    var brands = orderindb.SalesDetials.Where(O => !O.IsBundleItem).Select(O => O.Item.BrandId).Distinct().ToList();

                    try
                    {
                        foreach (var brand in brands)
                        {
                            SalesManger.IntegrateSalesOrder(orderindb, brand);

                        }
                        var created = SalesOrderWorkfowManager.AddAction(action);
                        db.SaveChanges();
                    }
                    catch (Exception ex)
                    {

                        throw;
                    }
                }
            }

        }

        public static bool IntegrateItemsAll(string UserId)
        {
            try
            {
                //string APIHost = "https://2begypt.com/Ellista/api/values/GetAll";

                string APIHost = MyConfigManager.GetIntegrationURL("intERPAllItemsURL");
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback
                   (
                      delegate { return true; }
                   );
            
                List<ProductERP> ERPproducts = Task.Run(() => IntItemManager.GetProducts(APIHost)).Result;
                ItemManager.ImportBrandsfromERP(ERPproducts, UserId);
                ItemManager.ImportCategoriesfromERP(ERPproducts, UserId);
                ItemManager.ImportItemsfromERP(ERPproducts, UserId);
                ItemManager.ImportItemStockfromERP(ERPproducts, UserId);


                return true;
            }
            catch (Exception ex)
            {
                ExceptionLoManager.LogException(ex.Message, "IntegrateItemsAll", JsonConvert.SerializeObject(ex));
                throw;
            }
        }

        public static bool IntegrateItemsAllStock(string UserId)
        {
            try
            {
                //string APIHost = "https://2begypt.com/Ellista/api/values/GetAll";

                string APIHost = MyConfigManager.GetIntegrationURL("intERPAllItemsURL");
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback
                   (
                      delegate { return true; }
                   );

                List<ProductERP> ERPproducts = Task.Run(() => IntItemManager.GetProducts(APIHost)).Result;
                //ItemManager.ImportBrandsfromERP(ERPproducts, UserId);
                //ItemManager.ImportCategoriesfromERP(ERPproducts, UserId);
                //ItemManager.ImportItemsfromERP(ERPproducts, UserId);
                ItemManager.ImportItemStockfromERP(ERPproducts, UserId);


                return true;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public static bool IntegrateItemsToday(string UserId)
        {
            try
            {
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback
                   (
                      delegate { return true; }
                   );
                //string APIHost = "https://app.2bcart.com/SKUs/api/values/GetModifiedProductsForToday";
                string APIHost = MyConfigManager.GetIntegrationURL("intERPModifiedItemsURL");
                List<ProductERP> ERPproducts = Task.Run(() => IntItemManager.GetProducts(APIHost)).Result;
                if (ERPproducts.Count > 0)
                {
                   ItemManager.ImportBrandsfromERP(ERPproducts, UserId);
                   ItemManager.ImportCategoriesfromERP(ERPproducts, UserId);
                    ItemManager.ImportItemsfromERP(ERPproducts, UserId);
                    ItemManager.ImportItemStockfromERP(ERPproducts, UserId);
                }
                return true;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public static bool IntegrateItemsBySKU(string UserId, string ItemSKU)
        {
            try
            {
                string APIHost = "https://2begypt.com/Ellista/api/values/GetSKU/"+ ItemSKU;
                //string APIHost = MyConfigManager.GetIntegrationURL("intERPModifiedItemsURL")+ ItemSKU;

               
                List<ProductERP> ERPproducts = Task.Run(() => IntItemManager.GetProducts(APIHost)).Result;
              //  ItemManager.ImportItemsfromERP(ERPproducts, UserId);
                if (ERPproducts.Count > 0)
                {
                    ItemManager.ImportCategoriesfromERP(ERPproducts, UserId);
                    ItemManager.ImportItemsfromERP(ERPproducts, UserId);
                    ItemManager.ImportItemStockfromERP(ERPproducts, UserId);
                }
                return true;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public static void CalculateDiscount()
        {
            try
            {
                SFAEntities ctx = new SFAEntities();

                List<int> salesOrderIds = ctx.SalesOrders.Where(i => i.StausId != 16 && i.Charges != 0).Select(o=> o.Id).ToList();
                //string[] groups =  { "MOB","ACC","ACC-HON","MOB-HON" };

               // List<ProductPrice> response = IntItemManager.GetActivePrice().Where(p => p.PriceGroup == "RDP" && items.Contains(p.ItemCode)).ToList();
                foreach (var salesId in salesOrderIds)
                {
                    SalesOrderManager.UpdateSalesOrderDiscount(salesId);
                }

            }
            catch (Exception ex)
            {

                throw;
            }


        }

        //public static bool SendSMS(string UserId, string ItemSKU)
        //{
        //    try
        //    {
                 
        //        var client = new RestClient("https://apis.cequens.com/auth/v1/tokens/");
        //        var request = new RestRequest("",Method.Post);
        //        request.AddHeader("accept", "application/json");
        //        request.AddHeader("content-type", "application/json");
        //        request.AddParameter("application/json", "{\"apiKey\":\"abc\",\"userName\":\"abc\"}", ParameterType.RequestBody);
        //        var response = client.Execute(request);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}


    }
}
