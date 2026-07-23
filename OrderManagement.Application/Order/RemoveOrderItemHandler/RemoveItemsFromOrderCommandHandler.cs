using Framework.Core.Bus;
using OrderManagement.Domain.Aggregates.Order.Repository;

namespace OrderManagement.Application.Order.RemoveOrderItemHandler;

public class RemoveItemsFromOrderCommandHandler : ICommandHandler<RemoveItemsFromOrderCommand>
{
    private readonly IOrderRepository _orderRepository;

    public RemoveItemsFromOrderCommandHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public void Handle(RemoveItemsFromOrderCommand command)
    {
        var order = _orderRepository.Get(command.OrderId);

        order.RemoveItems(command.ItemsId.ToArray());

        _orderRepository.Update(order);
    }
}