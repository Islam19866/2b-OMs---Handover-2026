using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Integration
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    //public class Address
    //{
    //    public AddressLine1 AddressLine1 { get; set; }
    //    public AddressLine2 AddressLine2 { get; set; }
    //    public Country Country { get; set; }
    //}

    //public class AddressLine1
    //{
    //    public string value { get; set; }
    //}

    //public class AddressLine2
    //{
    //    public string value { get; set; }
    //}

    public class ClientName
    {
        public string value { get; set; }
    }

    public class WareHouseID
    {
        public string value { get; set; }
    }

    public class Country
    {
        public string value { get; set; }
    }

    public class CustomerID
    {
        public string value { get; set; }
    }

    public class CustomerNameERP
    {
        public string value { get; set; }
    }

    public class MainContact
    {
        public Phone1 Phone1 { get; set; }
        public Phone2 Phone2 { get; set; }
        public Address Address { get; set; }
    }

    public class Phone1
    {
        public string value { get; set; }
    }

    public class Phone2
    {
        public string value { get; set; }
    }

    public class CustomerERP
    {
        public CustomerNameERP CustomerName { get; set; }
        public CustomerID CustomerID { get; set; }
        public WareHouseID WareHouseID { get; set; }
        public ClientName clientName { get; set; }
        public Status Status { get; set; }
        public MainContact MainContact { get; set; }
        public priceClassID priceClassID { get; set; }

    }

    public class Status
    {
        public string value { get; set; }
    }

    public class priceClassID
    {
        public string value { get; set; }
    }
}
