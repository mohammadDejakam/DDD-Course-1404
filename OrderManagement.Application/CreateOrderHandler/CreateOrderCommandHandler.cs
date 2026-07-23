using Framework.Core.Bus;
using Framework.Core.Domain;
using OrderManagement.Domain.Aggregates.Order;
using OrderManagement.Domain.Aggregates.Order.Repository;

namespace OrderManagement.Application.CreateOrderHandler
{
    public class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IGuidProvider _guidProvider;

        public CreateOrderCommandHandler(IOrderRepository orderRepository, IGuidProvider guidProvider)
        {
            _orderRepository = orderRepository;
            _guidProvider = guidProvider;
        }

        public void Handle(CreateOrderCommand command)
        {
            var order = Order.CreateOrder(_guidProvider.NewGuid(), command.CustomerId, command.Items);

            _orderRepository.Save(order);
        }
    }
}