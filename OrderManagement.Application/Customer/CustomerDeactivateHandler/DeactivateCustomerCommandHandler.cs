using Framework.Core.Bus;
using OrderManagement.Domain.Aggregates.Customer.Repository;

namespace OrderManagement.Application.Customer.CustomerDeactivateHandler;

public class DeactivateCustomerCommandHandler : ICommandHandler<DeactivateCustomerCommand>
{
    private readonly ICustomerRepository _customerRepository;

    public DeactivateCustomerCommandHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public void Handle(DeactivateCustomerCommand command)
    {
        var customer = _customerRepository.Get(command.CustomerId);

        customer.Deactivate();
    }
}