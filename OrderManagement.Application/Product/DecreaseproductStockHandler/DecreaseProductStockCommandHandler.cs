using Framework.Core.Bus;
using OrderManagement.Domain.Aggregates.Product.Repository;

namespace OrderManagement.Application.Product.DecreaseproductStockHandler;

public class DecreaseProductStockCommandHandler 
    : ICommandHandler<DecreaseProductStockCommand>
{
    private readonly IProductRepository _productRepository;


    public DecreaseProductStockCommandHandler(
        IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }


    public void Handle(DecreaseProductStockCommand command)
    {
        var product = _productRepository.Get(command.ProductId);


        product.DecreaseStock(command.Quantity);


        _productRepository.Update(product);
    }
}