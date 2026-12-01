using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
    public class CustomerDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string ShopName { get; set; }
        public string OwnerName { get; set; }
        public string Mobile { get; set; }
        public string Location { get; set; }
        public string PartnerId { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string Address { get; set; }
        public Nullable<System.DateTime> LastModified { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<bool> IsConfirmed { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string SalesRepId { get; set; }
        public Nullable<int> AreaId { get; set; }
        public string AreaName { get; set; }
        public Nullable<int> RegionId { get; set; }
        public string RegionName { get; set; }
        public Nullable<int> CustomerTypeId { get; set; }
        public string CustomerType { get; set; }
        public string NationalId { get; set; }
        public string Comment { get; set; }
        public Nullable<decimal> Balance { get; set; }

    }
    public class CustGeoLocation
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Address { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        
    }

    public class SearchCustomerDto
    {
        public string PartnerId { get; set; }
        public bool? IsConfirmed { get; set; }
        public int? ShopType { get; set; }
        public string SalesRepId { get; set; }
        public string UserId { get; set; }
        public int? Regionid { get; set; }

        public int? AreaId { get; set; }
        public int? GovernrateId { get; set; }
    
        public int? CustomerType { get; set; }
        public bool? IsActive { get; set; }

        public string CustomerCode { get; set; }
        
    }
}
