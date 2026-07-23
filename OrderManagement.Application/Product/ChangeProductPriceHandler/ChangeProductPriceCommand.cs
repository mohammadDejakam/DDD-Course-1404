using Framework.Core.Bus;
using OrderManagement.Domain;

namespace OrderManagement.Application.Product.ChangeProductPriceHandler;

public class ChangeProductPriceCommand : ICommand
{
    public Guid ProductId { get; init; }

    public decimal Price { get; init; }

    public Currency Currency { get; init; }
}