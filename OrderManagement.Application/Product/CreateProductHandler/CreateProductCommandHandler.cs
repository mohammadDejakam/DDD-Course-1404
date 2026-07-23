using Framework.Core.Bus;
using Framework.Core.Domain;
using OrderManagement.Domain;
using OrderManagement.Domain.Aggregates.Product.Repository;

namespace OrderManagement.Application.Product.CreateProductHandler;

public class CreateProductCommandHandler 
    : ICommandHandler<CreateProductCommand>
{
    private readonly IProductRepository _productRepository;
    private readonly IGuidProvider _guidProvider;


    public CreateProductCommandHandler(
        IProductRepository productRepository,
        IGuidProvider guidProvider)
    {
        _productRepository = productRepository;
        _guidProvider = guidProvider;
    }


    public void Handle(CreateProductCommand command)
    {
        var product = Domain.Aggregates.Product.Product.Create(
            _guidProvider.NewGuid(),
            command.Name,
            command.Description,
            new Money(
                command.Price,
                command.Currency),
            command.Stock);


        _productRepository.Save(product);
    }
}