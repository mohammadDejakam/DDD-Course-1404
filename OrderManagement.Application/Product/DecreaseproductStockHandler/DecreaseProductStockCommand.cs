using Framework.Core.Bus;

namespace OrderManagement.Application.Product.DecreaseproductStockHandler;

public class DecreaseProductStockCommand : ICommand
{
    public Guid ProductId { get; init; }

    public int Quantity { get; init; }
}