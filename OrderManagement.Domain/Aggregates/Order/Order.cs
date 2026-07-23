using Framework.Domain;
using OrderManagement.Domain.Aggregates.Customer;
using OrderManagement.Domain.Contract.Dto;
using OrderManagement.Domain.Contract.Event;

namespace OrderManagement.Domain.Aggregates.Order;

public class Order : AggregateRoot<Guid>
{
    private readonly List<OrderItem> _orderItems = new();


    private Order()
    {
    }


    private Order(
        Guid id,
        Guid customerId) : base(id)
    {
        Guard.AgainstEmpty(customerId, nameof(customerId));

        CustomerId = customerId;
        OrderDate = DateTime.UtcNow;
        Status = OrderStatus.Draft;
        TotalPrice = new Money(0, Currency.USD);
    }


    public Guid CustomerId { get; private set; }

    public DateTime OrderDate { get; private set; }

    public Money TotalPrice { get; private set; }

    public OrderStatus Status { get; private set; }


    public IReadOnlyCollection<OrderItem> OrderItems =>
        _orderItems.AsReadOnly();



    public static Order CreateOrder(
        Guid id,
        Guid customerId,
        List<OrderItemDto> items)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Order id cannot be empty");


        Guard.AgainstNull(items, nameof(items));


        if (!items.Any())
            throw new InvalidOperationException(
                "Order must contain at least one item.");


        var order = new Order(
            id,
            customerId);


        foreach(var item in items)
        {
            order.AddOrderItem(
                item.ProductId,
                item.Quantity,
                item.UnitPrice);
        }


        order.AddChanges(
            new OrderCreatedEvent(
                order.Id,
                items));


        return order;
    }



    public void AddOrderItem(
        Guid productId,
        int quantity,
        decimal unitPrice)
    {
        EnsureOrderIsEditable();


        if(productId == Guid.Empty)
            throw new ArgumentException(
                "Product id cannot be empty");


        Guard.AgainstOutOfRange(
            quantity,
            1,
            int.MaxValue,
            nameof(quantity));


        if(unitPrice <= 0)
            throw new ArgumentException(
                "Unit price must be greater than zero");


        var existing =
            _orderItems.FirstOrDefault(
                x => x.ProductId == productId);


        if(existing is not null)
        {
            existing.IncreaseQuantity(quantity);
        }
        else
        {
            _orderItems.Add(
                OrderItem.CreateOrderItem(
                    Guid.NewGuid(),
                    Id,
                    productId,
                    quantity,
                    unitPrice));
        }


        RecalculateTotal();
    }



    public void RemoveItems(
        IEnumerable<Guid> orderItemIds)
    {
        EnsureOrderIsEditable();


        Guard.AgainstNull(
            orderItemIds,
            nameof(orderItemIds));


        var ids = orderItemIds.ToHashSet();


        if(!ids.Any())
            throw new InvalidOperationException(
                "No items selected for removal");


        var removed =
            _orderItems.RemoveAll(
                x => ids.Contains(x.Id));


        if(removed == 0)
            throw new InvalidOperationException(
                "Order items not found");


        if(!_orderItems.Any())
            throw new InvalidOperationException(
                "Order cannot become empty");


        RecalculateTotal();
    }



    public void ChangeQuantity(
        Guid orderItemId,
        int quantity)
    {
        EnsureOrderIsEditable();


        Guard.AgainstOutOfRange(
            quantity,
            1,
            int.MaxValue,
            nameof(quantity));


        var item =
            _orderItems.FirstOrDefault(
                x => x.Id == orderItemId);


        if(item is null)
            throw new InvalidOperationException(
                "Order item not found");


        item.ChangeQuantity(quantity);


        RecalculateTotal();
    }



    public void Checkout()
    {
        if(Status != OrderStatus.Draft)
            throw new InvalidOperationException(
                "Only draft orders can checkout");


        if(!_orderItems.Any())
            throw new InvalidOperationException(
                "Cannot checkout empty order");


        Status = OrderStatus.PendingPayment;
    }



    public void MarkAsPaid()
    {
        if(Status != OrderStatus.PendingPayment)
            throw new InvalidOperationException(
                "Order is not waiting for payment");


        Status = OrderStatus.Paid;
    }



    public void Ship()
    {
        if(Status != OrderStatus.Paid)
            throw new InvalidOperationException(
                "Only paid orders can ship");


        Status = OrderStatus.Shipped;
    }



    public void Cancel()
    {
        if(Status == OrderStatus.Shipped)
            throw new InvalidOperationException(
                "Shipped order cannot be cancelled");


        if(Status == OrderStatus.Cancelled)
            return;


        Status = OrderStatus.Cancelled;
    }



    private void RecalculateTotal()
    {
        var total =
            _orderItems.Sum(
                x => x.TotalPrice);


        TotalPrice =
            new Money(
                total,
                Currency.USD);
    }



    private void EnsureOrderIsEditable()
    {
        if(Status != OrderStatus.Draft)
            throw new InvalidOperationException(
                "Order is not editable.");
    }
}