using Framework.Core.Bus;
using OrderManagement.Domain.Aggregates.Product.Repository;

namespace OrderManagement.Application.Product.IncreaseProductStockHandler;

public class IncreaseProductStockCommandHandler 
    : ICommandHandler<IncreaseProductStockCommand>
{
    private readonly IProductRepository _productRepository;


    public IncreaseProductStockCommandHandler(
        IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }


    public void Handle(IncreaseProductStockCommand command)
    {
        var product = _productRepository.Get(command.ProductId);


        product.IncreaseStock(command.Quantity);


        _productRepository.Update(product);
    }
}