using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Managers
{
    public class TargetManager
    {
        public static IEnumerable<TargetGroup> GetTargetGroups()
        {
            using (SFAEntities db = new SFAEntities())
            {
                return db.TargetGroups.Where(t => !t.Closed).ToList();
            }

        }
        public static IEnumerable<TargetCustomer> GetTargetCustomers()
        {
            using (SFAEntities db = new SFAEntities())
            {
                return db.TargetCustomers.ToList();
            }

        }
        public static IEnumerable<TargetSalesPerson> GetTargetSalesPersons()
        {
            using (SFAEntities db = new SFAEntities())
            {
                return db.TargetSalesPersons.ToList();
            }

        }
        public static string ImportCustomerTarget(int GroupId , DataTable dt, string UserID)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var targetlist = new List<TargetCustomer>();
                int   customerId;
                decimal requiredValue = 0;
                string customerCode;
                foreach (DataRow dr in (dt as DataTable).Rows)
                {  
                    requiredValue = Convert.ToDecimal(dr["RequiredValue"].ToString());
                    customerCode = dr["CustomerCode"].ToString();
                    customerId = ctx.Customers.Where(c => c.Code == customerCode).FirstOrDefault().Id;
                    targetlist.Add(new TargetCustomer
                    {
                        CustomerId= customerId,
                        GroupId=GroupId,
                        ItemScope = dr["ItemScope"].ToString(),
                        ItemValue = dr["ItemValue"].ToString(),
                        RequiredValue= requiredValue,
                        CreatedBy=UserID,
                        CreatedDate=DateTime.Now,
                        TargetType=1                        
                    });

                }
                try
                {
                    ctx.TargetCustomers.AddRange(targetlist);
                    ctx.SaveChanges();
                }
                catch (Exception ex)
                {

                    return ex.InnerException.InnerException.Message;
                }
            }
            return "Success";
        }
        public static decimal CalculateCustomerTarget(int customerId, string itemScope, string itemValue, int targetMonth, int targetYear, int targetTypeId =1)
        {
            try
            {
                decimal totalSales = 0;
                using (SFAEntities db = new SFAEntities())
                {
                    IQueryable<SalesDetial> aXSales = db.Set<SalesDetial>();

                    if (itemValue.ToLower() == "all")
                    {
                        aXSales = aXSales.Where(sa => sa.SalesOrder.CustomerId == customerId & sa.SalesOrder.CreatedDate.Month == targetMonth & sa.SalesOrder.CreatedDate.Year == targetYear);

                    }
                    else
                    {
                        switch (itemScope)
                        {

                            case "Brand":
                                {
                                    aXSales = aXSales.Where(sa => sa.Item.Brand.Name == itemValue & sa.SalesOrder.CustomerId == customerId & sa.SalesOrder.CreatedDate.Month == targetMonth & sa.SalesOrder.CreatedDate.Year == targetYear);
                                }
                                break;
                            case "Model":
                                {
                                    aXSales = aXSales.Where(sa => sa.Item.Model == itemValue & sa.SalesOrder.CustomerId == customerId & sa.SalesOrder.CreatedDate.Month == targetMonth & sa.SalesOrder.CreatedDate.Year == targetYear);

                                    // aXSales = aXSales.Where(sa => sa.Model == itemValue & sa.INVENTLOCATIONID == warehouseCode & sa.INVOICEDATE.Month == targetMonth & sa.INVOICEDATE.Year == targetYear);
                                    // .Sum(sa => (decimal?)sa.LINEAMOUNT) ?? 0;
                                }
                                break;
                            case "Item Code":
                                {
                                    aXSales = aXSales.Where(sa => sa.ItemId == itemValue & sa.SalesOrder.CustomerId == customerId & sa.SalesOrder.CreatedDate.Month == targetMonth & sa.SalesOrder.CreatedDate.Year == targetYear);

                                    // aXSales = aXSales.Where(sa => sa.Model == itemValue & sa.INVENTLOCATIONID == warehouseCode & sa.INVOICEDATE.Month == targetMonth & sa.INVOICEDATE.Year == targetYear);
                                    // .Sum(sa => (decimal?)sa.LINEAMOUNT) ?? 0;
                                }
                                break;
                            case "Item Group":
                                {
                                    aXSales = aXSales.Where(sa => sa.Item.ItemCategory.Name == itemValue & sa.SalesOrder.CustomerId == customerId & sa.SalesOrder.CreatedDate.Month == targetMonth & sa.SalesOrder.CreatedDate.Year == targetYear);

                                    //aXSales = aXSales.Where(sa => sa.ITEMGROUPID == itemValue & sa.INVENTLOCATIONID == warehouseCode & sa.INVOICEDATE.Month == targetMonth & sa.INVOICEDATE.Year == targetYear);
                                    //.Sum(sa => (decimal?)sa.LINEAMOUNT) ?? 0;

                                }
                                break;

                        }
                    }

                    switch (targetTypeId)
                    {
                        case 1:
                            {
                                totalSales = aXSales.Sum(sa => sa.Total) ?? 0;
                            }
                            break;
                        case 2:
                            {
                                totalSales = aXSales.Sum(ax => ax.Qty) ;
                            }
                            break;
                        case 3:
                            {
                                totalSales = aXSales.Select(c => c.SalesOrder.CustomerId).Distinct().Count();
                            }
                            break;
                        default:
                            break;
                    }
                }
                return totalSales;
            }
            catch (Exception ex)
            {

                return 0;
            }
        }
        public static void UpdateCustomerTargetValue(int customerId, int targetMonth, int targetYear)
        {
            try
            {

            using (SFAEntities db = new SFAEntities())
            {
               var targets =  db.TargetCustomers.Where(c => c.TargetGroup.Month == targetMonth & c.TargetGroup.Year == targetYear & c.CustomerId == customerId);
                foreach (var target in targets)
                {
                    target.AcheivedValue= CalculateCustomerTarget(target.CustomerId, target.ItemScope, target.ItemValue, target.TargetGroup.Month, target.TargetGroup.Year, target.TargetType);
                        target.ModifiedDate = DateTime.Now;

                    }
                    db.SaveChanges();
            }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public decimal CalculateSalesPersonTarget(string salesId, string itemScope, string itemValue, int targetMonth, int targetYear, int targetTypeId = 1)
        {
            decimal totalSales = 0;
            using (SFAEntities db = new SFAEntities())
            {
                IQueryable<SalesDetial> aXSales = db.Set<SalesDetial>();

                if (itemValue.ToLower() == "all")
                {
                    aXSales = aXSales.Where(sa => sa.SalesOrder.CreatedBy == salesId & sa.SalesOrder.CreatedDate.Month == targetMonth & sa.SalesOrder.CreatedDate.Year == targetYear);

                }
                else
                {
                    switch (itemScope)
                    {

                        case "Brand":
                            {
                                aXSales = aXSales.Where(sa => sa.Item.BrandId == itemValue & sa.SalesOrder.CreatedBy == salesId & sa.SalesOrder.CreatedDate.Month == targetMonth & sa.SalesOrder.CreatedDate.Year == targetYear);
                            }
                            break;
                        case "Model":
                            {
                                aXSales = aXSales.Where(sa => sa.Item.Model == itemValue & sa.SalesOrder.CreatedBy == salesId & sa.SalesOrder.CreatedDate.Month == targetMonth & sa.SalesOrder.CreatedDate.Year == targetYear);

                                // aXSales = aXSales.Where(sa => sa.Model == itemValue & sa.INVENTLOCATIONID == warehouseCode & sa.INVOICEDATE.Month == targetMonth & sa.INVOICEDATE.Year == targetYear);
                                // .Sum(sa => (decimal?)sa.LINEAMOUNT) ?? 0;
                            }
                            break;
                        case "Group":
                            {
                                aXSales = aXSales.Where(sa => sa.Item.CategoryId == itemValue & sa.SalesOrder.CreatedBy == salesId & sa.SalesOrder.CreatedDate.Month == targetMonth & sa.SalesOrder.CreatedDate.Year == targetYear);

                                //aXSales = aXSales.Where(sa => sa.ITEMGROUPID == itemValue & sa.INVENTLOCATIONID == warehouseCode & sa.INVOICEDATE.Month == targetMonth & sa.INVOICEDATE.Year == targetYear);
                                //.Sum(sa => (decimal?)sa.LINEAMOUNT) ?? 0;

                            }
                            break;

                    }
                }

                switch (targetTypeId)
                {
                    case 1:
                        {
                            totalSales = aXSales.Sum(sa => (decimal?)sa.Total) ?? 0;
                        }
                        break;
                    case 2:
                        {
                            totalSales = aXSales.Sum(ax => ax.Qty);
                        }
                        break;
                    case 3:
                        {
                            totalSales = aXSales.Select(c => c.SalesOrder.CustomerId).Distinct().Count();
                        }
                        break;
                    default:
                        break;
                }
            }
            return totalSales;
        } 
        public static string ImportSalesPersonTarget(int GroupId ,DataTable dt, string UserID)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var targetlist = new List<TargetSalesPerson>();
                decimal requiredValue = 0;
                string salesPersonCode , salesPersonId;
                foreach (DataRow dr in (dt as DataTable).Rows)
                {
                    requiredValue = Convert.ToDecimal(dr["RequiredValue"].ToString());
                    salesPersonCode = dr["SalesPersonCode"].ToString();
                    salesPersonId = ctx.AspNetUsers.Where(u => u.UserName == salesPersonCode).FirstOrDefault().Id;
                    targetlist.Add(new TargetSalesPerson
                    {
                        SalesPersonId = salesPersonId,
                       GroupId=GroupId,
                        TargetYear = 0,
                        TargetMonth = 0,
                        ItemScope = dr["ItemScope"].ToString(),
                        ItemValue = dr["ItemValue"].ToString(),
                        RequiredValue = requiredValue,
                        CreatedBy = UserID,
                        CreatedDate = DateTime.Now,
                        TargetType = 1
                    });

                }
                try
                {
                    ctx.TargetSalesPersons.AddRange(targetlist);
                    ctx.SaveChanges();
                }
                catch (Exception ex)
                {

                    return ex.InnerException.InnerException.Message;
                }
            }
            return "Success";
        }
        public static void UpdateTargetGroupStatus(int targetGroupId,int statusId , bool IsClosed =false)
        {
            using (SFAEntities db = new SFAEntities())
            {
                TargetGroup targetGroup = db.TargetGroups.Find(targetGroupId);
                if (targetGroup != null)
                {
                        targetGroup.StatusId = statusId;
                    if (IsClosed)
                    {
                        targetGroup.Closed = true;
                        targetGroup.ClosedDate = DateTime.Now;
                    }
                        db.SaveChanges();
                }
                else
                {
                    throw new Exception("Target Group Not Exist");
                }
            }
        }

        public static void CalculateCustomerTargetByGroupId(int targetGroupId)
        {
            using (SFAEntities db = new SFAEntities())
            {
                var customerTargets = db.TargetCustomers.Where(t => t.GroupId == targetGroupId);
                foreach (var item in customerTargets)
                {
                    UpdateCustomerTargetValue(item.CustomerId, item.TargetGroup.Month, item.TargetGroup.Year);

                }
            }
        }

        public static void CalculateCustomerTargetCurrent(int CustomerId , DateTime invoiceDate)
        {
            using (SFAEntities db = new SFAEntities())
            {
                List<int> targetGroupIdList = db.TargetGroups.Where(g => g.Month == invoiceDate.Month & g.Year == invoiceDate.Year).Select(t=>t.Id).ToList();
                if (targetGroupIdList.Count > 0)
                {
                    var customerTargets = db.TargetCustomers.Where(t => targetGroupIdList.Contains(t.GroupId) & t.CustomerId==CustomerId);
                    foreach (var item in customerTargets)
                    {
                        UpdateCustomerTargetValue(item.CustomerId, item.TargetGroup.Month, item.TargetGroup.Year);

                    }
                }
            }
        }
    }
}
