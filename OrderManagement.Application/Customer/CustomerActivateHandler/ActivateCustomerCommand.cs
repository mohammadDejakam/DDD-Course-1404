using Framework.Core.Bus;

namespace OrderManagement.Application.Customer.CustomerActivateHandler;

public class ActivateCustomerCommand : ICommand
{
    public Guid CustomerId { get; set; }

}