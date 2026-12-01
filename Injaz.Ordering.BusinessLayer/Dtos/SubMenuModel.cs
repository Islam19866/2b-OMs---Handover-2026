using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
    public class SubMenuModel
    {
        public int Id { get; set; }
        public string EnName { get; set; }
        public string ArName { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }
        public Nullable<int> OrderNumber { get; set; }
        public string icon { get; set; }
        public bool Selected { get; set; }
        public Menu Menu { get; set; }
    }
}
