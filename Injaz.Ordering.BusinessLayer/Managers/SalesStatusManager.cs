using BusinessLayer.Utilities;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Managers
{
   public class SalesStatusManager
    {
        public static IEnumerable<SalesStatusDto> GetSalesStatus()
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var salesStatus = ctx.SalesStatuses.Where(i=>i.IsMobileStatus.HasValue).ToList();
                return MyMapper.MappList<SalesStatus, SalesStatusDto>(salesStatus);

            }

        }
    }
}
