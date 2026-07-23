using Framework.Core.Bus;
using OrderManagement.Domain.Contract.Dto;

namespace OrderManagement.Application.Order.AddOrderItem;

public class AddNewItemsToOrderCommand : ICommand
{
    public Guid OrderId { get; set; }
    public List<OrderItemDto> Items { get; set; }

    public CommandValidationResult Validate()
    {
        return CommandValidationResult.SuccessResult();
    }
}