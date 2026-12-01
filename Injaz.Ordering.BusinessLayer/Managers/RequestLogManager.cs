using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Managers
{

    public static class RequestLogManager
    {

        public static RequestLog FindRequestLog(string refernce)
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                return ctx.RequestLogs.FirstOrDefault(i => i.Reference == refernce);
            }
        }

        public static bool NewRequest(RequestLog log)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                ctx.RequestLogs.Add(log);
                if (ctx.SaveChanges() > 0)
                    return true;
                else
                    return false;
            }
        }

        public static bool UpdateResponse(RequestLog log)
        {

            using (SFAEntities ctx = new SFAEntities())
            {
                var currentLog = ctx.RequestLogs.FirstOrDefault(i => i.Reference == log.Reference);
                currentLog.Time = DateTime.Now;
                currentLog.Response = log.Response;
                if (ctx.SaveChanges() > 0)
                    return true;
                else
                    return false;
            }
        }

        public static List<RequestLog> FindRequestLogs(string refernce)
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                return ctx.RequestLogs.Where(i => i.Reference == refernce).ToList();
            }
        }

        public static List<RequestLog1> FindRequestLogs1(string refernce)
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                return ctx.RequestLogs1.Where(i => i.ClientReference == refernce).ToList();
            }
        }


    }

}

