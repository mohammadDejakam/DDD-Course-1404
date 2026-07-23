using Framework.Core.Bus;
using OrderManagement.Domain;
using OrderManagement.Domain.Aggregates.Product.Repository;

namespace OrderManagement.Application.Product.ChangeProductPriceHandler;

public class ChangeProductPriceCommandHandler 
    : ICommandHandler<ChangeProductPriceCommand>
{
    private readonly IProductRepository _productRepository;


    public ChangeProductPriceCommandHandler(
        IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }


    public void Handle(ChangeProductPriceCommand command)
    {
        var product = _productRepository.Get(command.ProductId);


        product.ChangePrice(
            new Money(
                command.Price,
                command.Currency));


        _productRepository.Update(product);
    }
}