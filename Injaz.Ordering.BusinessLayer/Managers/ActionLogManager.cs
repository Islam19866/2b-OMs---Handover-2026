using BusinessLayer.Utilities;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Managers
{
 public class ActionLogManager
    {
        public static IEnumerable<ActionsLog> SearchOrderActionsLog(SearchActionLogDto searchActionLogDto)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var predicate = PredicateBuilder.True<ActionsLog>();
                if (searchActionLogDto.StatuId.HasValue)
                {
                    predicate = predicate.And(s => s.TargetStatusId == searchActionLogDto.StatuId.Value);

                }
                if (!string.IsNullOrEmpty(searchActionLogDto.Actor))
                {
                    predicate = predicate.And(s => s.CreatedBy == searchActionLogDto.Actor);

                }
                if (searchActionLogDto.OrderId.HasValue)
                {
                    predicate = predicate.And(s => s.Id == searchActionLogDto.OrderId.Value);

                }
                if (!string.IsNullOrEmpty(searchActionLogDto.FromDate) && !string.IsNullOrEmpty(searchActionLogDto.Todate))
                {
                    DateTime dtFrom = Convert.ToDateTime(searchActionLogDto.FromDate);
                    DateTime dtto = Convert.ToDateTime(searchActionLogDto.Todate);
                    predicate = predicate.And(s => DbFunctions.TruncateTime(s.Date) >= DbFunctions.TruncateTime(dtFrom)
                                           && DbFunctions.TruncateTime(s.Date) <= DbFunctions.TruncateTime(dtto));

                }
             

                var actions = ctx.ActionsLogs.Where(predicate).Include(a=>a.AspNetUser).Include(a => a.SalesStatus).Include(a => a.SalesStatus1)
                    .Include(a => a.ActionReason).ToList();
               
                return actions;
            }

        }

    }
}
