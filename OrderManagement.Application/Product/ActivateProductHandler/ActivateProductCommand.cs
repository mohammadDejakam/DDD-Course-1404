using Framework.Core.Bus;

namespace OrderManagement.Application.Product.ActivateProductHandler;

public class ActivateProductCommand : ICommand
{
    public Guid ProductId { get; init; }
}