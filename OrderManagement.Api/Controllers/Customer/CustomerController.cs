using Framework.Core.Bus;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Customer.CreateCustomerHandler;
using OrderManagement.Application.Customer.CustomerActivateHandler;
using OrderManagement.Application.Customer.CustomerChangeEmailHandler;
using OrderManagement.Application.Customer.CustomerDeactivateHandler;

namespace OrderManagement.Api.Controllers.Customer;

[ApiController]
[Route("[controller]")]
public class CustomerController : ControllerBase
{
    private readonly ICommandBus _commandBus;

    public CustomerController(ICommandBus commandBus)
    {
        _commandBus = commandBus;
    }


    [HttpPost(nameof(CreateCustomer))]
    public IActionResult CreateCustomer(CreateCustomerCommand command)
    {
        _commandBus.Send(command);

        return Ok();
    }


    [HttpPost(nameof(ChangeCustomerEmail))]
    public IActionResult ChangeCustomerEmail(ChangeCustomerEmailCommand command)
    {
        _commandBus.Send(command);

        return Ok();
    }


    [HttpPost(nameof(ActivateCustomer))]
    public IActionResult ActivateCustomer(ActivateCustomerCommand command)
    {
        _commandBus.Send(command);

        return Ok();
    }


    [HttpPost(nameof(DeactivateCustomer))]
    public IActionResult DeactivateCustomer(DeactivateCustomerCommand command)
    {
        _commandBus.Send(command);

        return Ok();
    }
}