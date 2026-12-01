

namespace Injaz.Ordering.BusinessLayer.Utilites
{
    public enum SalesOrderStatusEnum
    {
        Created = 1,
        Confirmed = 2,
        ReadyToShip = 3,
        InProgress = 4,
        Delivered = 5,
        NotDelivered = 7,
        Canceled = 8,
        Invoiced= 12,
        Returned =14,
        Integrated =16

    }

    public enum SalesOrderWorkflowActionEnum
    {
        ConfirmOrder = 1,
        AssignOrder = 2,
        DeliveryReceive = 3,
        DeliverOrder = 4,
        NotDelivered = 5,
        CancelOrder = 6,
        InvoiceOrder=7,
        ReturnOrder = 8,
        IntegrateOrder=9,
            ReturnInvoice=10
    }
}
