using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Injaz.Ordering.Context.DatabBases;
using System.Transactions;

namespace Injaz.Ordering.BusinessLayer.Managers
{
    public static class WarehouseManager
    {
        public static void WarehouseTransactionInsert(WarehouseTransaction transactions, bool isAllocated = false)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    using (SFAEntities ctx = new SFAEntities())
                    {
                        ctx.Database.CommandTimeout = 200;
                        var reference = ctx.WarehouseTransactions.Where(trx => trx.Ref == transactions.Ref & trx.TypeCode == transactions.TypeCode).FirstOrDefault();
                        
                        ctx.WarehouseTransactions.Add(transactions);
                        ctx.SaveChanges();
                    }

                    WarehouseStock warehouseStock = new WarehouseStock
                    {
                        ItemCode = transactions.ItemCode,
                        WarehouseCode = transactions.WarehouseCode,
                        Qty = isAllocated?0: transactions.Qty,
                        AllocatedQty=isAllocated?transactions.Qty:0
                    };

                    WarehouseStockUpdate(warehouseStock);
                    scope.Complete();
                }
                catch (Exception ex)
                {
                    scope.Dispose();
                    throw;
                }

               }
        }
        public static WarehouseTransaction WarehouseTransactionFind(string reference, string type)
        {
                    using (SFAEntities ctx = new SFAEntities())
                    {
                        WarehouseTransaction warehouseTransaction = ctx.WarehouseTransactions.Where(trx => trx.Ref == reference & trx.TypeCode == type).FirstOrDefault();
                        return warehouseTransaction;
                    }
      
        }

        public static void WarehouseStockUpdate(WarehouseStock warehouseStock)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                ctx.Database.CommandTimeout = 200;
                WarehouseStock _warehouseStock = ctx.WarehouseStocks
                    .Where(st=>st.ItemCode==warehouseStock.ItemCode && st.WarehouseCode== warehouseStock.WarehouseCode).FirstOrDefault();

                if (_warehouseStock != null)
                {
                    // update
                    _warehouseStock.Qty = _warehouseStock.Qty + warehouseStock.Qty;
                }
                else
                {
                    // Add
                ctx.WarehouseStocks.Add(warehouseStock);

                }
                ctx.SaveChanges();
            }
        }
        public static Warehouse FindByPartnerId(string PartnerId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                Warehouse warehouse = ctx.Partners.Where(p => p.Code==PartnerId).FirstOrDefault().Warehouse;
                return warehouse;
            }
        }

        public static List<Warehouse> FindAll()
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                List<Warehouse> warehouseList = ctx.Warehouses.Where(p => p.IsActive).ToList();
                return warehouseList;
            }
        }
        public static List<Warehouse> FindListPartnerId(string PartnerId)
        {
            var whList = new List<Warehouse>();
            using (SFAEntities ctx = new SFAEntities())
            {
                Warehouse warehouse = ctx.Partners.Where(p => p.Code == PartnerId).FirstOrDefault().Warehouse;
                whList.Add(warehouse);
                return whList;
            }
        }

    }
}
