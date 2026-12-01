using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Integration
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Address
    {
        public string value { get; set; }
    }

    public class CustomerName
    {
        public string value { get; set; }
    }

    public class Email
    {
        public string value { get; set; }
    }

    public class Gender
    {
        public string value { get; set; }
    }

    public class Mobile
    {
        public string value { get; set; }
    }

    public class ClientERP
    {
        public CustomerName CustomerName { get; set; }
        public Email Email { get; set; }
        public Address address { get; set; }
        public Gender Gender { get; set; }
        public Mobile Mobile { get; set; }
    }


}
