using Framework.Core.Bus;

namespace OrderManagement.Application.Customer.CustomerChangeEmailHandler;

public class ChangeCustomerEmailCommand : ICommand
{
    public Guid CustomerId { get; set; }

    public string Email { get; set; }
 
}