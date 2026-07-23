using Framework.Core.Bus;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Order.AddOrderItem;
using OrderManagement.Application.Order.CreateOrderHandler;
using OrderManagement.Application.Order.RemoveOrderItemHandler;

namespace OrderManagement.Api.Controllers.Order
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly ICommandBus _commandBus;

        public OrderController(ICommandBus commandBus)
        {
            _commandBus = commandBus;
        }

        [HttpPost(nameof(CreateOrder))]
        public IActionResult CreateOrder(CreateOrderCommand command)
        {
            _commandBus.Send(command);
            return Ok();
        }

        [HttpPost(nameof(AddNewItemsToOrder))]
        public IActionResult AddNewItemsToOrder(AddNewItemsToOrderCommand command)
        {
            _commandBus.Send(command);
            return Ok();
        }

        [HttpPost(nameof(RemoveItemsFromOrder))]
        public IActionResult RemoveItemsFromOrder(RemoveItemsFromOrderCommand command)
        {
            _commandBus.Send(command);
            return Ok();
        }
    }
}