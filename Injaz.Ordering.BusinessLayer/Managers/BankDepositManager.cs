using BusinessLayer.Utilities;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace Injaz.Ordering.BusinessLayer.Managers
{
   public class BankDepositManager
    {
        public static IEnumerable<BankDeposit> SearchBankDeposit(BankDepositDto BankDepositDto)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var predicate = PredicateBuilder.True<BankDeposit>();
               
                if (!string.IsNullOrEmpty(BankDepositDto.PartnerId))
                {
                    predicate = predicate.And(c => c.PartnerId == BankDepositDto.PartnerId);

                }
                if (BankDepositDto.IsPosted.HasValue)
                {
                    predicate = predicate.And(c => c.IsPosted == BankDepositDto.IsPosted.Value);

                }
                var result = ctx.BankDeposits.Where(predicate).Include(b => b.AspNetUser).
               Include(b => b.AspNetUser1).Include(b => b.Partner).Include(b => b.Bank);
                return result.ToList();
            }

        }
    }
}
