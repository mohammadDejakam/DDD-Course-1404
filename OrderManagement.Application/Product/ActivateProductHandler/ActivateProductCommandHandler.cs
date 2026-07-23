using Framework.Core.Bus;
using OrderManagement.Domain.Aggregates.Product.Repository;

namespace OrderManagement.Application.Product.ActivateProductHandler;

public class ActivateProductCommandHandler 
    : ICommandHandler<ActivateProductCommand>
{
    private readonly IProductRepository _productRepository;


    public ActivateProductCommandHandler(
        IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }


    public void Handle(ActivateProductCommand command)
    {
        var product = _productRepository.Get(command.ProductId);


        product.Activate();


        _productRepository.Update(product);
    }
}