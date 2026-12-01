using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
    public class NotificationDto
    {
        public int Count { get; set; }
        public List<UserNotification> Notifications { get; set; }
    }

    public class UserNotification
    {
        public int OrderId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
    }
}
