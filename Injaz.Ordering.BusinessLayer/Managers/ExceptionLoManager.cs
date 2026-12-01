using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Managers
{
   public class ExceptionLoManager
    {
        public static void LogException(string Exception ,string MethodName,string Notes)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var _exceptionLog = new ExceptionLog();
                _exceptionLog.Time = DateTime.Now;
                _exceptionLog.MethodName = MethodName;
                _exceptionLog.Notes = Notes;
                _exceptionLog.Exception = Exception;
                ctx.ExceptionLogs.Add(_exceptionLog);
                ctx.SaveChanges();
            }
        }
    }
}
