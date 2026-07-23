using Framework.Core.Bus;
using Framework.Core.Domain;
using OrderManagement.Domain.Aggregates.Customer;
using OrderManagement.Domain.Aggregates.Customer.Repository;

namespace OrderManagement.Application.Customer.CreateCustomerHandler;

public class CreateCustomerCommandHandler : ICommandHandler<CreateCustomerCommand>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IGuidProvider _guidProvider;

    public CreateCustomerCommandHandler(
        ICustomerRepository customerRepository,
        IGuidProvider guidProvider)
    {
        _customerRepository = customerRepository;
        _guidProvider = guidProvider;
    }

    public void Handle(CreateCustomerCommand command)
    {
        var customer = Domain.Aggregates.Customer.Customer.Create(
            _guidProvider.NewGuid(),
            command.Name,
            command.LastName,
            new Email(command.Email),
            command.Age);

        _customerRepository.Save(customer);
    }
}