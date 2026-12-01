using Injaz.Ordering.Context.DatabBases;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
    public class SalesOrderDto
    {
        public int Id { get; set; }
        public string SalesNumber { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerComment { get; set; }
        public string PartnerId { get; set; }
        public string PartnerName { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string IntegrationNumber { get; set; }
        public String StatusName { get; set; }
        public Nullable<System.DateTime> DeliveryDate { get; set; }
        public String DeliveryStatuName { get; set; }
        public String DeliveryReasonName { get; set; }
        public string DeliveryNote { get; set; }
        public Nullable<decimal> Total { get; set; }
        public ICollection<SalesDetialDto> SalesDetials { get; set; }
        public string CustomerLocation { get;  set; }
        public string CustomerAddress { get;  set; }
        public string CustomerPhone { get;  set; }
    }

    public class SalesOrderModelDto
    {
        public int Id { get; set; }
        public string SalesNumber { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerAddress { get; set; }
        public string CustomerLocation { get; set; }
        public string CustomerComment { get; set; }
        public string PartnerId { get; set; }
        public string PartnerName { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string IntegrationNumber { get; set; }
        public String StatusName { get; set; }
        public Nullable<System.DateTime> DeliveryDate { get; set; }
        public String DeliveryStatuName { get; set; }
        public String DeliveryReasonName { get; set; }
        public string DeliveryNote { get; set; }
        public Nullable<decimal> Total { get; set; }
        public  ICollection<SalesDetialDto> SalesDetials { get; set; }
    }

    public class CreateSalesOrderDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int? Id { get; set; }
        public string SalesNumber { get; set; }
        public int CustomerId { get; set; }
        public string PartnerId { get; set; }
        public string IntegrationNumber { get; set; }
        public Nullable<System.DateTime> DeliveryDate { get; set; }
        public string DeliveryNote { get; set; }
        public Nullable<decimal> Total { get; set; }
        public Nullable<int> DeliveryReasonId { get; set; }
        public Nullable<int> DeliveryStatus { get; set; }
        public bool UseBalance { get; set; }
        public Nullable<decimal> CopounDiscount { get; set; }
        public Nullable<int> CouponId { get; set; }
        public virtual ICollection<SalesDetialDto> SalesDetials { get; set; }
    }

    public partial class SalesDetialDto
    {
        public int Id { get; set; }
        public int SalesOrderId { get; set; }
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public int Qty { get; set; }
        public Nullable<decimal> Cost { get; set; }
        public decimal Price { get; set; }
        public string Serials { get; set; }
        public Nullable<decimal> Total { get; set; }
        public string ImagePath { get; set; }
        public bool IsBundle { get; set; }
        public string ParentItemId { get;  set; }
        public bool IsBundleItem { get; set; }
        public List<SalesDetialDto> Childs { get; set; }
    }
    
    public class AssignOrderDto
    {
        public int OrderID { get; set; }
        public string UserId { get; set; }
        public DateTime PlannedDeliverydate { get; set; }
    }
    public class SearchSalesOrderDto
    {
        public string SONumber { get; set; }
        public string UserId { get; set; }
        public int? StatuId { get; set; }
        public string PartnerId { get; set; }
        public string FromDate { get; set; }
        public string Todate { get; set; }
        public string SalesRepId { get; set; }
    }
    public class TemplateSalesOrderDto
    {
       
        public string PartnerId { get; set; }
        public string FromDate { get; set; }
        public string Todate { get; set; }
        public string Brandid { get; set; }
    }

    public class TemplateSalesOrderResultDto
    {

        public string PartnerCode { get; set; }
        public string PartnerName { get; set; }
        public string Warehouse { get; set; }
        public string Brand { get; set; }
        public string ItemCode  { get; set; }
        public string ItemName { get; set; }
        public string Qty { get; set; }
        public string InvoicedDate  { get; set; }
        public string CreatedDate { get; set; }
        public string DeliveryDate { get; set; }
        public string Status { get; set; }
        public string SalesOrderNumber { get; set; }
        public string IntegrationNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerCode { get; set; }
        public decimal Amount { get; set; }
        public decimal ItemPrice { get; set; }
        public string BundelCode { get; set; }
        public bool? IsBundleItem { get; set; }
        public string ParentBundle { get; set; }
        public string ShopType { get; set; }
        public decimal Charges { get; set; }
        public string SalesRepId { get; set; }
    }
}
