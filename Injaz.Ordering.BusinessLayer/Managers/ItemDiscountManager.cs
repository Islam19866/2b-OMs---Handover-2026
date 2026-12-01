using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Managers
{
    public class ItemDiscountManager
    {

        public static decimal GetItemDiscount(string ItemId, int Qty)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                decimal price = 0;
                Item item = ctx.Items.Where(i => i.Code == ItemId).FirstOrDefault();
                if (item != null)
                    price = item.Price.Value;

                var itemDiscount = ctx.ItemDiscounts.Where(
                    d => d.ItemId == ItemId
                    && Qty >= d.QtyFrom && Qty <= d.QtyTo
                    && d.DateFrom <= DateTime.Now
                    && d.DateTo >= DateTime.Now
                    ).FirstOrDefault();

                if (itemDiscount == null)
                {
                    return 0;
                }
                else
                {
                    decimal discountValue = 0;

                    switch (itemDiscount.DiscountTypeId)
                    {
                        case 1: // Discount Amount
                            discountValue = itemDiscount.DiscountValue;
                            break;
                        case 2: // New Price
                            discountValue = price - itemDiscount.DiscountValue;
                            break;
                        case 3: // Discount %
                            discountValue = price * itemDiscount.DiscountValue;
                            break;
                        default:
                            break;
                    }
                    return discountValue * Qty;
                }

            }
        }
    }
}
