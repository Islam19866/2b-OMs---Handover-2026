using AutoMapper.XpressionMapper;
using Injaz.Ordering.Context.DatabBases;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Injaz.Ordering.BusinessLayer.Dtos.Models
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);

    public class SalePostResponse
    {
        public string id { get; set; }
        public int rowNumber { get; set; }
        public string note { get; set; }
        public ClientName ClientName { get; set; }
        public CustomerID CustomerID { get; set; }
        public OrderNbr OrderNbr { get; set; }


    }

   

    public class GetInvoiceResponse
    {
        [JsonProperty("odata.metadata")]
        public string odatametadata { get; set; }
        public List<Value> value { get; set; }
    }

    public class Value
    {
        public string InvoiceNbr { get; set; }
    }

    public class SalesGetResponse
    {
        public string id { get; set; }
        public int rowNumber { get; set; }
        public string note { get; set; }
        public ClientName ClientName { get; set; }
        public CustomerID CustomerID { get; set; }
        public OrderNbr OrderNbr { get; set; }
        public OrderTotal OrderTotal { get; set; }
        public DiscountTotal DiscountTotal { get; set; }
        public List<Detail> Detail { get; set; }
    }

    public class Detail
    {
        public InventoryID InventoryID { get; set; }
        public Quantity Quantity { get; set; }
        public UnitPrice UnitPrice { get; set; }

    }
    public class DiscountTotal
    {
        public decimal value { get; set; }
    }

    public class OrderTotal
    {
        public decimal value { get; set; }
    }

    public class OrderNbr
    {
        public string value { get; set; }
    }
    public class Branch
    {
        public string value { get; set; }
    }

    public class ClientName
    {
        public string Value { get; set; }
    }

    public class CustomerID
    {
        public string value { get; set; }
    }

    public class ERPDetail
    {
        public InventoryID InventoryID { get; set; }
        public Quantity Quantity { get; set; }
        public UnitPrice UnitPrice { get; set; }

        public DiscountAmount DiscountAmount { get; set; }
        public WareHouseID WareHouseID { get; set; }
        public string PaymentMethod { get; set; }

        //// return
        //public OrderQty OrderQty { get; set; }
        //public InvoiceNbr InvoiceNbr { get; set; }
        //public InvoiceType InvoiceType { get; set; }
        //public InvoiceLineNbr InvoiceLineNbr { get; set; }
    }

    public class ReturnDetail
    {
        public InventoryID InventoryID { get; set; }
        // return
        public OrderQty OrderQty { get; set; }
        public InvoiceNbr InvoiceNbr { get; set; }
        public InvoiceType InvoiceType { get; set; }
        public InvoiceLineNbr InvoiceLineNbr { get; set; }
    }
    public class InventoryID
    {
        public string value { get; set; }
    }

    public class IsMagento
    {
        public string value { get; set; }
    }

    public class MagentoPayment
    {
        public string value { get; set; }
    }

    public class OrderType
    {
        public string value { get; set; }
    }

    public class PaymentRef
    {
        public string value { get; set; }
    }

    public class Quantity
    {
        public decimal value { get; set; }
    }

    public class OrderQty
    {
        public decimal value { get; set; }
    }

    public class InvoiceLineNbr
    {
        public string value { get; set; }
    }

    public class InvoiceNbr
    {
        public string value { get; set; }
    }

    public class InvoiceType
    {
        public string value { get; set; }
    }

    public class SalesOrderERPModel
    {
        public CustomerID CustomerID { get; set; }
        public MagentoPayment MagentoPayment { get; set; }
        public IsMagento IsMagento { get; set; }
        public OrderType OrderType { get; set; }
        public Branch Branch { get; set; }
        public PaymentRef PaymentRef { get; set; }
        public Hold Hold { get; set; }
        public List<ERPDetail> Details { get; set; }
        public ClientName ClientName { get; set; }
    }

    public class ReturnrderERPModel
    {
        public CustomerID CustomerID { get; set; }
        public OrderType OrderType { get; set; }
        public IsMagento IsMagento { get; set; }
        public Branch Branch { get; set; }
        public Hold Hold { get; set; }
        public List<ReturnDetail> Details { get; set; }
        public ClientName ClientName { get; set; }
    }

    public class Hold
    {
        public bool value { get; set; }
    }

    public class UnitPrice
    {
        public decimal value { get; set; }
    }

    public class WareHouseID
    {
        public string value { get; set; }
    }

    public class DiscountAmount
    {
        public decimal value { get; set; }
    }
    

}