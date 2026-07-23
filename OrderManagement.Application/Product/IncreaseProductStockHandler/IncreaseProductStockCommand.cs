using Framework.Core.Bus;

namespace OrderManagement.Application.Product.IncreaseProductStockHandler;

public class IncreaseProductStockCommand : ICommand
{
    public Guid ProductId { get; init; }

    public int Quantity { get; init; }
}