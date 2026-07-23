namespace OrderManagement.Domain;

public enum Currency
{
    Rial=0,
    Euro=1,
    USD=2,
}
public enum OrderStatus
{
    Draft,
    PendingPayment,
    Paid,
    Shipped,
    Cancelled
}