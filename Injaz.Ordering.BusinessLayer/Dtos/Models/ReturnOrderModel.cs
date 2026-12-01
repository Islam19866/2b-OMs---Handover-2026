//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Injaz.Ordering.BusinessLayer.Dtos.Models
//{
//   public class ReturnOrderModel
//    {

//    }

//    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
//    public class Branch
//    {
//        public string value { get; set; }
//    }

//    public class ClientName
//    {
//        public string Value { get; set; }
//    }

//    public class CustomerID
//    {
//        public string value { get; set; }
//    }

//    public class Detail
//    {
//        public InventoryID InventoryID { get; set; }
//        public OrderQty OrderQty { get; set; }
//        public WareHouseID WareHouseID { get; set; }
//        public InvoiceNbr InvoiceNbr { get; set; }
//        public InvoiceType InvoiceType { get; set; }
//        public InvoiceLineNbr InvoiceLineNbr { get; set; }
//    }

//    public class Hold
//    {
//        public bool value { get; set; }
//    }

//    public class InventoryID
//    {
//        public string value { get; set; }
//    }

//    public class InvoiceLineNbr
//    {
//        public string value { get; set; }
//    }

//    public class InvoiceNbr
//    {
//        public string value { get; set; }
//    }

//    public class InvoiceType
//    {
//        public string value { get; set; }
//    }

//    public class IsMagento
//    {
//        public string value { get; set; }
//    }

//    public class OrderQty
//    {
//        public double value { get; set; }
//    }

//    public class OrderType
//    {
//        public string value { get; set; }
//    }

//    public class Root
//    {
//        public CustomerID CustomerID { get; set; }
//        public OrderType OrderType { get; set; }
//        public IsMagento IsMagento { get; set; }
//        public Branch Branch { get; set; }
//        public Hold Hold { get; set; }
//        public List<Detail> Details { get; set; }
//        public ClientName ClientName { get; set; }
//    }

//    public class WareHouseID
//    {
//        public string value { get; set; }
//    }


//}
