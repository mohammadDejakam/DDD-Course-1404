using Framework.Core.Bus;
using OrderManagement.Domain.Aggregates.Order.Repository;

namespace OrderManagement.Application.Order.AddOrderItem
{
    public class AddNewItemsToOrderCommandHandler : ICommandHandler<AddNewItemsToOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;

        public AddNewItemsToOrderCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public void Handle(AddNewItemsToOrderCommand command)
        {
            var order = _orderRepository.Get(command.OrderId);
            foreach (var item in command.Items)
            {
                order.AddOrderItem(item.ProductId, item.Quantity, item.UnitPrice);
            }
            _orderRepository.Update(order);
        }
    }
}