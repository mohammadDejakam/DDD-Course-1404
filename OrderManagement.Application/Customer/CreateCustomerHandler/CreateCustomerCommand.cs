using Framework.Core.Bus;

namespace OrderManagement.Application.Customer.CreateCustomerHandler;

public class CreateCustomerCommand : ICommand
{
    public string Name { get; set; }

    public string LastName { get; set; }

    public string Email { get; set; }

    public int Age { get; set; }
  
}