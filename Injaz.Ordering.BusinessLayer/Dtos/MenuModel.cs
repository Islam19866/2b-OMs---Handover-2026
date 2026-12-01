using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
    public class MenuModel
    {
        public string EnName { get; set; }
        public string ArName { get; set; }
        public string Icon { get; set; }
        public virtual ICollection<SubMenuModel> SubMenus { get; set; }
    }
}
