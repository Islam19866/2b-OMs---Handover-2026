using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
  public class BankDepositDto
    {
        public string PartnerId { get; set; }
        public bool? IsPosted { get; set; }
    }
}
