using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Managers
{
    public  class CreditNotesManager
    {
       
    public static void AddCreditNote(CreditNote newCreditNote)
    {
        using (SFAEntities db = new SFAEntities())
        {
                db.CreditNotes.Add(newCreditNote);
               db.SaveChanges();
         }
    }
        public static void DeleteCreditNote(int creditNoteId)
        {
            using (SFAEntities db = new SFAEntities())
            {
                CreditNote creditNote = db.CreditNotes.Find(creditNoteId);
                if(creditNote !=null)
                 db.CreditNotes.Remove(creditNote);

                db.SaveChanges();
            }
        }
        public static void PostCreditNote(int CreditNoteId , string userId)
        {
            using (SFAEntities db = new SFAEntities())
            { 
                CreditNote creditNote = db.CreditNotes.Find(CreditNoteId);
                if (creditNote != null)
                {
                    if (creditNote.IsPosted)
                        throw new Exception("Credit Note already posted");
                    Customer cust = db.Customers.Find(creditNote.CustomerId);
                    creditNote.IsPosted = true;
                    creditNote.PostedDate = DateTime.Now;
                    creditNote.PostedBy = userId;
                    db.SaveChanges();

                    CustomerTransaction trans = new CustomerTransaction()
                    {
                        Amount = creditNote.Customer.Balance.Value,
                        CustomerId = creditNote.CustomerId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = userId,
                        Ref = creditNote.Id.ToString(),
                        //TransactionType= (int)CustomerTransactionTypesEnum.Invoice
                        TransactionType = 3
                    };


                    db.CustomerTransactions.Add(trans);
                    db.SaveChanges();

                    cust.Balance = cust.Balance + creditNote.Amount;
                    db.SaveChanges();


                }   
            }
        }
    }
}
