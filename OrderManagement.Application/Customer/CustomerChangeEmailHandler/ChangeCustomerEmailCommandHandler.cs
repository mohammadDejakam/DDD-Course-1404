using Framework.Core.Bus;
using OrderManagement.Domain.Aggregates.Customer;
using OrderManagement.Domain.Aggregates.Customer.Repository;

namespace OrderManagement.Application.Customer.CustomerChangeEmailHandler;

public class ChangeCustomerEmailCommandHandler : ICommandHandler<ChangeCustomerEmailCommand>
{
    private readonly ICustomerRepository _customerRepository;

    public ChangeCustomerEmailCommandHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public void Handle(ChangeCustomerEmailCommand command)
    {
        var customer = _customerRepository.Get(command.CustomerId);

        customer.ChangeEmail(new Email(command.Email));

    }
}