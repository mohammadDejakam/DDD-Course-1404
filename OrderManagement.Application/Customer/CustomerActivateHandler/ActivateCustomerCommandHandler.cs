using Framework.Core.Bus;
using OrderManagement.Domain.Aggregates.Customer.Repository;

namespace OrderManagement.Application.Customer.CustomerActivateHandler;

public class ActivateCustomerCommandHandler : ICommandHandler<ActivateCustomerCommand>
{
    private readonly ICustomerRepository _customerRepository;

    public ActivateCustomerCommandHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public void Handle(ActivateCustomerCommand command)
    {
        var customer = _customerRepository.Get(command.CustomerId);

        customer.Activate();
    }
}