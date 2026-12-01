using AutoMapper;
using BusinessLayer.Utilities;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Injaz.Ordering.BusinessLayer.Utilites;

namespace Injaz.Ordering.BusinessLayer.Managers
{
   public class CustomerManager
    {

        public static IEnumerable<CustomerDto> GetCustomers(string userId,string partnerId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                ctx.Database.CommandTimeout = 200;
                IEnumerable<Customer> Customers = ctx.Customers.Where(cust=> cust.IsConfirmed == true 
                && cust.IsActive == true && cust.PartnerId == partnerId && cust.SalesRepId==userId);

                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<Customer, CustomerDto>().ForMember(x => x.AreaName,
                        i => i.MapFrom(o => o.Area.Name));

                    cfg.CreateMap<Customer, CustomerDto>().ForMember(x => x.RegionName,
                      i => i.MapFrom(o => o.Region.Name));

                    cfg.CreateMap<Customer, CustomerDto>().ForMember(x => x.CustomerType,
                      i => i.MapFrom(o => o.CustomerType.Name));


                });

                var result =MyMapper.MappList<Customer, CustomerDto>(Customers, mapperConfig);
                result = result.OrderBy(i => i.ShopName);
                return result;
            }

        }


        public static CustomerDto GetCustomerById(int customerId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                ctx.Database.CommandTimeout = 200;
                Customer Customers = ctx.Customers.Find(customerId);

                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<Customer, CustomerDto>().ForMember(x => x.AreaName,
                        i => i.MapFrom(o => o.Area.Name));

                    cfg.CreateMap<Customer, CustomerDto>().ForMember(x => x.RegionName,
                      i => i.MapFrom(o => o.Region.Name));

                    cfg.CreateMap<Customer, CustomerDto>().ForMember(x => x.CustomerType,
                      i => i.MapFrom(o => o.CustomerType.Name));


                });

                var result = MyMapper.Map<Customer, CustomerDto>(Customers, mapperConfig);
             
                return result;
            }

        }





        public static IEnumerable<CouponDto> GetCustomeCoupons(int customerId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var currentDate = DateTime.Now;
                ctx.Database.CommandTimeout = 200;
                IEnumerable<Coupon> Coupons = ctx.Coupons.Where(i=>i.CustomerId==customerId && !i.IsSetteled && i.ExpiryDate>currentDate);

              
                var result = MyMapper.MappList<Coupon, CouponDto>(Coupons);

                return result;
            }

        }




        public static IEnumerable<TagetCustomerModel> GetCustomerTarget(TargetSearchModel model)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                if (model.Year==0)
                {
                    model.Year = DateTime.Now.Year;
                }

                if (model.Month==0)
                {
                    model.Month = DateTime.Now.Month;
                }
                var targets= ctx.TargetCustomers.Where(i => i.TargetGroup.Year == model.Year && i.TargetGroup.Month== model.Month && i.CustomerId==model.CustomerId);

               
               

                var result = MyMapper.MappList<TargetCustomer, TagetCustomerModel>(targets);
                
                return result;
            }

        }

        public static IEnumerable<CustomerDto> SearchCustomer(string SearchText,string userId,string partnerId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                ctx.Database.CommandTimeout = 200;
                IEnumerable<Customer> Customers = ctx.Customers.Where(cust=>(cust.ShopName.Contains(SearchText)|| cust.Mobile.Contains(SearchText))
                &&cust.IsConfirmed==true && cust.IsActive == true && cust.SalesRepId==userId && cust.PartnerId==partnerId );
                MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<Customer, CustomerDto>().ForMember(x => x.AreaName,
                        i => i.MapFrom(o => o.Area.Name));

                    cfg.CreateMap<Customer, CustomerDto>().ForMember(x => x.RegionName,
                      i => i.MapFrom(o => o.Region.Name));

                    cfg.CreateMap<Customer, CustomerDto>().ForMember(x => x.CustomerType,
                      i => i.MapFrom(o => o.CustomerType.Name));


                });
                return MyMapper.MappList<Customer, CustomerDto>(Customers,mapperConfig);
            }

        }

        public static CustomersPerMonthDto GetCustomersPerUserAndMonth(string userId,int month =0)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                if (month==0)
                {
                    month = DateTime.Now.Month;
                }

                int invStatus=(int)SalesOrderStatusEnum.Invoiced;
                int integratedStatus = (int)SalesOrderStatusEnum.Integrated;


                var count = ctx.SalesOrders.Where(i => (i.StausId== invStatus || i.StausId==integratedStatus)
                && i.CreatedBy == userId 
                && i.CreatedDate.Month == month).Select(o => o.CustomerId).Distinct().Count();

               //int count= ctx.Customers.Count(i => i.IsConfirmed.HasValue && i.IsConfirmed.Value
               // && i.IsActive && i.CreatedBy==userId && i.CreatedDate.Month == month
               //  && custs.);

                return new CustomersPerMonthDto() { Month = month, CustomerCount = count };
                
            }

        }

        public static IEnumerable<CustomerDto> GetCustomersByIndex(int Index,string partnerId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var customerPaginationCount = ctx.AppSettings.FirstOrDefault().CustomersPagginationCount1;
                IEnumerable<Customer> Customers = ctx.Customers.Where(i=>i.IsActive && i.IsActive 
                && i.IsConfirmed.HasValue &&i.IsConfirmed.Value && i.PartnerId==partnerId ).OrderBy(customer => customer.Id)
                    .Skip(customerPaginationCount * Index)
                    .Take(customerPaginationCount); 
                return MyMapper.MappList<Customer, CustomerDto>(Customers);
            }

        }
        public static void ConfirmCustomer(string Code, string SalesRepId, int Id)
        {
        using (SFAEntities ctx = new SFAEntities())
            {
            Customer customer = ctx.Customers.Find(Id);

                if (customer != null)
                {

                    customer.IsConfirmed = true;
                    customer.IsActive = true;
                    customer.Code = Code;
                    if(!string.IsNullOrEmpty(SalesRepId))
                       customer.SalesRepId = SalesRepId;

                    AspNetUser user = ctx.AspNetUsers.Where(u => u.CustomerId == customer.Id).FirstOrDefault();

                    if (user != null)
                    {
                        user.LockoutEnabled = true;
                        user.Active = true;


                        // set customer roles
                        user.AspNetRoles.Clear();
                        List<AspNetRole> roles = ctx.AspNetRoles.Where(r => r.Id == "45842999-1888-4e16-9401-d4de7e83f5ca").ToList(); ;
                        user.AspNetRoles = roles;
                        
                    }
                    
                    ctx.SaveChanges();
                }
           
        }
    }
        public static void UpdateCustomerIntegrationFlag(int customerId,int ExternalId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                Customer customer = ctx.Customers.Find(customerId);
                if (customer != null)
                {
                    // 1 if client is added and 2 if client and customer added
                    customer.ExternalId = ExternalId.ToString();
                    ctx.SaveChanges();
                }
            }

        }

        public static CustomerDto AddCustomer(Customer customer,string partnerId,string userId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                var cust=ctx.Customers.FirstOrDefault(i => i.Mobile == customer.Mobile);

                if (cust !=null)
                {
                    return MyMapper.Map<Customer, CustomerDto>(cust);
                }

                ctx.Customers.Add(customer);
                customer.IsActive = true;
                customer.IsConfirmed = false;
                customer.PartnerId = partnerId;
                customer.SalesRepId = userId;
                customer.CreatedDate = DateTime.Now;
                customer.CreatedBy = userId;

                var id = ctx.SaveChanges();
                customer.Code = "C-" + customer.Id;

                ctx.SaveChanges();


                return MyMapper.Map<Customer, CustomerDto>(customer);
            }

        }

        public static IEnumerable< CustomerAreaDto> GetCustomerAreas(int? governrateId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                var areas =   ctx.Areas.Where(i => i.IsActive && i.GovernrateId== governrateId);

                return MyMapper.MappList<Area, CustomerAreaDto>(areas);
            }

        }

        public static IEnumerable<CustomerRegionsDto> GetCustomerRegions()
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                var regions =ctx.Regions.Where(i => i.IsActive);
                return MyMapper.MappList<Region, CustomerRegionsDto>(regions);
            }

        }

        public static IEnumerable<GovernrateDto> GetCustomerGovernrates(int regionId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                
                var govs = ctx.Governrates.Where(i => i.RegionId == regionId);

                return MyMapper.MappList<Governrate, GovernrateDto>(govs);
            }

        }

        public static IEnumerable<CustomertTypesDto> GetCustomerTypes()
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                var types = ctx.CustomerTypes;
                return MyMapper.MappList<CustomerType, CustomertTypesDto>(types);
            }

        }
        public static IEnumerable<Customer> SearchCustomerPortal(SearchCustomerDto searchCustomerDto)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
               
                var user = ctx.AspNetUsers.FirstOrDefault(u => u.Id == searchCustomerDto.UserId);
                var partnerSalesReps = ctx.AspNetUsers.Where(u => u.PartnerId == user.PartnerId).Select(u=>u.Id).ToList();
                var predicate = PredicateBuilder.True<Customer>();
                if (searchCustomerDto.ShopType.HasValue)
                {
                    predicate = predicate.And(c => c.CustomerTypeId == searchCustomerDto.ShopType.Value);

                }
                if (!string.IsNullOrEmpty(searchCustomerDto.CustomerCode))
                {
                    predicate = predicate.And(c => c.Code == searchCustomerDto.CustomerCode);

                }
                if (!string.IsNullOrEmpty(searchCustomerDto.PartnerId))
                {
                    predicate = predicate.And(c => c.PartnerId == searchCustomerDto.PartnerId);

                }
                else
                {
                    if(user.IsFullAccess==false)
                    {
                        predicate = predicate.And(c => c.PartnerId == user.PartnerId);
                    }
                }
                if (searchCustomerDto.IsConfirmed.HasValue)
                {
                    predicate = predicate.And(c => c.IsConfirmed == searchCustomerDto.IsConfirmed.Value);

                }
                if (searchCustomerDto.IsActive.HasValue)
                {
                    predicate = predicate.And(c => c.IsActive == searchCustomerDto.IsActive.Value);

                }
                if (!string.IsNullOrEmpty(searchCustomerDto.SalesRepId))
                {
                    predicate = predicate.And(c => c.SalesRepId == searchCustomerDto.SalesRepId);

                }
                else
                {
                    if (user.IsFullAccess == false)
                    {
                        predicate = predicate.And(c => partnerSalesReps.Contains(c.SalesRepId));
                    }
                }
                if (searchCustomerDto.Regionid.HasValue)
                {
                    predicate = predicate.And(c => c.RegionId == searchCustomerDto.Regionid.Value);

                }
                if (searchCustomerDto.CustomerType.HasValue)
                {
                    predicate = predicate.And(c => c.CustomerTypeId == searchCustomerDto.CustomerType.Value);

                }

                if (searchCustomerDto.AreaId.HasValue)
                {
                    predicate = predicate.And(c => c.AreaId == searchCustomerDto.AreaId.Value);

                }
                if (searchCustomerDto.GovernrateId.HasValue)
                {
                    predicate = predicate.And(c => c.GovernrateId == searchCustomerDto.GovernrateId.Value);

                }

                var customers = ctx.Customers.Where(predicate).Include(c => c.Area).
               Include(c => c.AspNetUser).Include(c => c.AspNetUser1).
               Include(c => c.AspNetUser2).Include(c => c.CustomerType).Include(c => c.Region).
               Include(c => c.Partner).Include(c => c.Area).Include(c => c.Governrate);
                return customers.ToList();
            }

        }

    }
}
