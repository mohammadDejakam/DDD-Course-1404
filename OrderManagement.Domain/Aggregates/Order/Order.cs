using Framework.Domain;
using OrderManagement.Domain.Contract.Dto;
using OrderManagement.Domain.Contract.Event;

namespace OrderManagement.Domain.Aggregates.Order;

public class Order : AggregateRoot<Guid>
{
    private readonly List<OrderItem> _orderItems = new();

    private Order()
    {
    }

    private Order(Guid id, Guid customerId) : base(id)
    {
        CustomerId = customerId;
        OrderDate = DateTime.UtcNow;
        Status = OrderStatus.Draft;
        TotalPrice = new Money(0, Currency.USD);
    }

    public Guid CustomerId { get; private set; }

    public DateTime OrderDate { get; private set; }

    public Money TotalPrice { get; private set; }

    public OrderStatus Status { get; private set; }

    public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

    public static Order CreateOrder(
        Guid id,
        Guid customerId,
        List<OrderItemDto> items)
    {
        if (items is null || items.Count == 0)
            throw new InvalidOperationException("Order must contain at least one item.");

        var order = new Order(id, customerId);

        foreach (var item in items)
        {
            order.AddOrderItem(item.ProductId, item.Quantity, item.UnitPrice);
        }

        order.AddChanges(new OrderCreatedEvent(order.Id, items));

        return order;
    }

    public void AddOrderItem(Guid productId, int quantity, decimal unitPrice)
    {
        EnsureOrderIsEditable();

        if (quantity <= 0)
            throw new InvalidOperationException("Quantity must be greater than zero.");

        var existing = _orderItems.FirstOrDefault(x => x.ProductId == productId);

        if (existing is not null)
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

    public void RemoveItems(IEnumerable<Guid> orderItemIds)
    {
        EnsureOrderIsEditable();

        var ids = orderItemIds.ToHashSet();

        var removedCount = _orderItems.RemoveAll(x => ids.Contains(x.Id));

        if (removedCount == 0)
            throw new InvalidOperationException("No order items were found.");

        RecalculateTotal();
    }

    public void ChangeQuantity(Guid orderItemId, int quantity)
    {
        EnsureOrderIsEditable();

        var item = _orderItems.FirstOrDefault(x => x.Id == orderItemId);

        if (item is null)
            throw new InvalidOperationException("Order item not found.");

        item.ChangeQuantity(quantity);

        RecalculateTotal();
    }

    public void Checkout()
    {
        if (_orderItems.Count == 0)
            throw new InvalidOperationException("Cannot checkout an empty order.");

        Status = OrderStatus.PendingPayment;
    }

    public void MarkAsPaid()
    {
        if (Status != OrderStatus.PendingPayment)
            throw new InvalidOperationException("Order is not waiting for payment.");

        Status = OrderStatus.Paid;
    }

    public void Ship()
    {
        if (Status != OrderStatus.Paid)
            throw new InvalidOperationException("Only paid orders can be shipped.");

        Status = OrderStatus.Shipped;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Shipped)
            throw new InvalidOperationException("Shipped orders cannot be cancelled.");

        Status = OrderStatus.Cancelled;
    }

    private void RecalculateTotal()
    {
        var total = _orderItems.Sum(x => x.TotalPrice);

        TotalPrice = new Money(total, Currency.USD);
    }

    private void EnsureOrderIsEditable()
    {
        if (Status != OrderStatus.Draft)
            throw new InvalidOperationException("Order can no longer be modified.");
    }
}