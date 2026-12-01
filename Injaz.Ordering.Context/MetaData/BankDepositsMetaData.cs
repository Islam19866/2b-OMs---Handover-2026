using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.Context.DatabBases
{
    [MetadataType(typeof(BankDepositsMetaData))]
    public partial class BankDeposit
    {
    }
   public class BankDepositsMetaData
    {
        [Required(ErrorMessage = "Please Enter BankName")]
        public int BankId { get; set; }
        [Required(ErrorMessage = "Please Enter Amount")]
        public decimal Amount { get; set; }
    }
}
