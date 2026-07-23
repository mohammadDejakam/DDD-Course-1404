using Framework.Domain;
using OrderManagement.Domain.Contract.Dto;
using OrderManagement.Domain.Contract.Event;

namespace OrderManagement.Domain.Aggregates.Order
{
    public class Order : AggregateRoot<Guid>
    {
        private Order()
        {
        }

        private Order(Guid id, Guid customerId) : base(id)
        {
            CustomerId = customerId;
        }

        private List<OrderItem> _orderItems = new List<OrderItem>();

        public IEnumerable<OrderItem> OrderItems => _orderItems.AsReadOnly();

        public DateTime OrderDate { get; private set; }
        public decimal TotalPrice { get; private set; }
        public Guid CustomerId { get; private set; }

        public static Order CreateOrder(Guid id, Guid customerId, List<OrderItemDto> orderItems)
        {
            var order = new Order(id, customerId);
            foreach (var item in orderItems)
            {
                order.AddOrderItem(item.ProductId, item.Quantity, item.UnitPrice);
            }

            order.AddChanges(new OrderCreatedEvent(id, orderItems));
            return order;
        }

        public void AddOrderItem(Guid productId, int quantity, decimal unitPrice)
        {
            _orderItems.Add(OrderItem.CreateOrderItem(Guid.NewGuid(), Id, productId, quantity, unitPrice));
        }

        public void RemoveItem(Guid[] orderItemIds)
        {
            _orderItems.RemoveAll(x => orderItemIds.Contains(x.Id));
        }
    }
}