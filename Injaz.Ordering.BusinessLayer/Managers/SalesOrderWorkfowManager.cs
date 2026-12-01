using BusinessLayer.Utilities;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Managers
{
    public static class SalesOrderWorkfowManager
    {
        public static bool ValidateAction(int SalesorderId, int actionId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var workflowId = ctx.Workflows.FirstOrDefault(i => i.Entity == "SalesOrder").Id;
                var currentOrder = ctx.SalesOrders.Find(SalesorderId);
                var step = ctx.WorkflowSteps.Where(i => i.WorkflowId == workflowId && i.SourceStatus == currentOrder.StausId && i.ActionId == actionId);
                if (step != null && step.Count() > 0)
                {

                    return true;

                }
                return false;

            }

        }

        public static bool AddAction(AddWorkflowActionModel wfAction)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var workflowId = ctx.Workflows.FirstOrDefault(i => i.Entity == "SalesOrder").Id;
                var currentOrder = ctx.SalesOrders.Find(wfAction.OrderId);
                var step = ctx.WorkflowSteps.FirstOrDefault(i => i.WorkflowId == workflowId && i.ActionId == wfAction.ActionId && i.SourceStatus == currentOrder.StausId);
                if (step != null)
                {

                    bool created = CreateAction(wfAction.OrderId, step, wfAction);

                    var currentAction = ctx.WorkflowActions.Find(wfAction.ActionId);

                    if (created)
                    {
                        if (currentAction.NotifyOwner.HasValue && currentAction.NotifyOwner.Value)
                        {
                            List<Notification> lst = new List<Notification>();

                            Notification note = new Notification()
                            {
                                Date = DateTime.Now,
                                Readed = false,
                                Ref = "So-" + wfAction.OrderId,
                                UserId = currentOrder.CreatedBy,
                                Message = "Order 'So-'" + wfAction.OrderId.ToString() 
                                + " changed to status " + step.SalesStatus1.Name
                                + " expected delivery at " + wfAction.PlannedDeliverydate,
                                
                                Title = currentAction.Name + " Action (So-" + wfAction.OrderId + ")",
                                MessageAr = "الطلب رقم 'So-'" + wfAction.OrderId.ToString() 
                                + " تحول الي " + step.SalesStatus1.NameAr
                                 + " الوقت المتوقع للتوصيل  " + wfAction.PlannedDeliverydate,

                                TitleAr = "تم الشحن" + " (So-" + wfAction.OrderId + ")",

                            };

                            lst.Add(note);

                            if (!string.IsNullOrEmpty(currentOrder.AssignedTo))
                            {
                                Notification note1 = new Notification()
                                {
                                    Date = DateTime.Now,
                                    Readed = false,
                                    Ref = "So-" + wfAction.OrderId,
                                    UserId = currentOrder.AssignedTo,
                                    Message = "Order 'So-'" + wfAction.OrderId.ToString() + " changed to status " + step.SalesStatus1.Name
                                    +" expected delivery at " + wfAction.PlannedDeliverydate,
                                    Title = currentAction.Name + " Action (So-" + wfAction.OrderId + ")",
                                    OrderId= wfAction.OrderId
                                };

                                lst.Add(note1);
                            }


                            NotificationManager.SendNotificationAsync(lst);
                            //ctx.Notifications.AddRange(lst);
                            //ctx.SaveChanges();
                        }

                    }
                    return created;

                }
                return false;
            }
        }

       

        private static bool CreateAction(int orderId, WorkflowStep step, AddWorkflowActionModel wfAction)
        {

            using (SFAEntities ctx = new SFAEntities())
            {
                List<DataLog> dataLog = new List<DataLog>();

                var log = new ActionsLog()
                {

                    OrderId = orderId,
                    ActionId = wfAction.ActionId,
                    SourceStatusId = step.SourceStatus,
                    Date = DateTime.Now,
                    TargetStatusId = step.TargetStatus,
                    Entity = "SalesOrder",
                    ReasonId = wfAction.ReasonId,
                    CreatedBy = wfAction.UserId,
                    comment = wfAction.Comment,
                   

                };

                try
                {
                    using (var transaction = ctx.Database.BeginTransaction())
                    {

                        ctx.ActionsLogs.Add(log);
                        ctx.SaveChanges();

                        var order = ctx.SalesOrders.Find(orderId);
                        order.StausId = step.TargetStatus;
                      
                        ctx.Entry(order).State = EntityState.Modified;
                        ctx.SaveChanges();

                        if (wfAction.DataLog != null && wfAction.DataLog.Count > 0)
                        {
                            var data = MyMapper.MappList<DataLogModel, DataLog>(wfAction.DataLog);

                            ctx.DataLogs.AddRange(data);
                        }

                        ctx.SaveChanges();
                        transaction.Commit();

                      
                        return true;
                    }
                }
                catch (DbUpdateException ex)
                {

                    if (ex.InnerException != null && ex.InnerException.InnerException != null)
                    {
                        if (ex.InnerException.InnerException is SqlException)
                        {
                            var sqlException = (SqlException)ex.InnerException.InnerException;
                            //unique constraint exception
                            if (sqlException.Number == 2627)
                            {
                                return true;
                            }
                        }

                    }


                    return false;
                }
                catch (Exception)
                {

                    return false;
                }



            }

        }

        public static IEnumerable<string> GetNextActions(int CurrentStatus,string UserId)
        {
            var actions = new List<string>();
            using (SFAEntities ctx = new SFAEntities())
            {
                var nextActions = ctx.WorkflowSteps.Where(w => w.SourceStatus == CurrentStatus).Select(x => x.ActionId).ToList();
                var user = ctx.AspNetUsers.FirstOrDefault(u => u.Id == UserId);
                foreach (var action in nextActions)
                {
                    foreach (var role in user.AspNetRoles)
                    {
                        var useraction = ctx.RolesActions.FirstOrDefault(a => a.RoleId == role.Id && a.ActionId == action);
                        if(useraction!=null)
                        {
                            actions.Add(useraction.WorkflowAction.Description);
                        }
                    }
                  
                }

            }
            return actions;
        }

        public static IEnumerable<WorkflowStatusModel> GetWorkFlowStatus()
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var list = ctx.SalesStatuses;
                return MyMapper.MappList<SalesStatus, WorkflowStatusModel>(list);
            }
        }
    }
}
