using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Managers
{
    public class IncentiveManager
    {
        public static void CalculateCustomerIncentive(int targetGroupId, string userId, int targetTypeId = 1)
        {
            decimal totalIncentiveAmount = 0;
            using (SFAEntities db = new SFAEntities())
            {
                var targetCustomers = db.P_CustomerTargets(targetGroupId);
                foreach (var item in targetCustomers)
                {
                    totalIncentiveAmount = GetTargetIncentive(targetGroupId, item.RequiredValue.Value, item.AcheivedValue.Value);

                    if (totalIncentiveAmount > 0)
                    {
                        CreditNote creditNote = db.CreditNotes.Where(c => c.GroupId == targetGroupId
                                                                        & c.CustomerId == item.CustomerId).FirstOrDefault();
                        if (creditNote == null)
                        {
                            CreditNotesManager.AddCreditNote(new CreditNote
                            {
                                Amount = totalIncentiveAmount,
                                CustomerId = item.CustomerId,
                                GroupId = targetGroupId,
                                CreatedBy = userId,
                                CreatedDate = DateTime.Now,
                                Description = String.Format("Target Percentage {0}  ", Math.Round((item.AcheivedValue.Value / item.RequiredValue.Value), 2))
                            });
                        }
                        else
                        {
                            creditNote.Amount = totalIncentiveAmount;
                            creditNote.CustomerId = item.CustomerId;
                            creditNote.CreatedBy = userId;
                            creditNote.CreatedDate = DateTime.Now;
                            creditNote.Description = String.Format("Target Percentage {0}  ", Math.Round((item.AcheivedValue.Value / item.RequiredValue.Value), 2));
                           
                        }
                    }
                }
                db.SaveChanges();
            }
        }

        public static void PostCustomerIncentive(int targetGroupId, string userId, int targetTypeId = 1)
        {
            using (SFAEntities db = new SFAEntities())
            {
                var creditNotes = db.CreditNotes.Where(t=>t.GroupId== targetGroupId);
                foreach (var item in creditNotes)
                {
                    CreditNotesManager.PostCreditNote(item.Id,userId);
                }
            }
        }
        public static void RollbackCustomerIncentive(int targetGroupId, string userId, int targetTypeId = 1)
        {
            using (SFAEntities db = new SFAEntities())
            {
                var creditNotes = db.CreditNotes.Where(t => t.GroupId == targetGroupId);
                foreach (var item in creditNotes)
                {
                    CreditNotesManager.DeleteCreditNote(item.Id);
                }
            }
        }

        public static decimal GetTargetIncentive(int targetGroupId, decimal RequiredValue, decimal AcheivedValue = 1)
        {
            decimal totalIncentiveA = 0;
            using (SFAEntities db = new SFAEntities())
            {
                decimal acheivedPercentage = Math.Round(AcheivedValue / RequiredValue * 100, 0);
                TargetIncentive targetIncentive = db.TargetIncentives.Where(t => t.GroupId == targetGroupId & t.ValueFrom <= acheivedPercentage & t.ValueTo >= acheivedPercentage).FirstOrDefault();
                if (targetIncentive != null)
                    totalIncentiveA = targetIncentive.Amount;
            }
            return totalIncentiveA;
        }

    }
}
