using Framework.Core.Bus;

namespace OrderManagement.Application.Customer.CustomerDeactivateHandler;

public class DeactivateCustomerCommand : ICommand
{
    public Guid CustomerId { get; set; }
}