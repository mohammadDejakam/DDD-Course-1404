using Framework.Core.Bus;
using OrderManagement.Domain;

namespace OrderManagement.Application.Product.CreateProductHandler;

public class CreateProductCommand : ICommand
{
    public string Name { get; init; } = null!;

    public string Description { get; init; } = null!;

    public decimal Price { get; init; }

    public Currency Currency { get; init; }

    public int Stock { get; init; }
}