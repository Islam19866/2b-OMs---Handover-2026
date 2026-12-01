using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
    public class AccountModel
    {
        public string Id { get; set; }
        //  [Required(ErrorMessage ="ادخل الاسم")]
        public string Name { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }
        public string UserName { get; set; }
        public Nullable<bool> Active { get; set; }
        public string PartnerName { get; set; }
        public string CustomerName { get; set; }
        public virtual ICollection<AspNetRole> AspNetRoles { get; set; }

    }
}
