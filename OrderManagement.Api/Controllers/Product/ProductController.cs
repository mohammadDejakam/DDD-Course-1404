using Framework.Core.Bus;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Product.ActivateProductHandler;
using OrderManagement.Application.Product.ChangeProductPriceHandler;
using OrderManagement.Application.Product.CreateProductHandler;
using OrderManagement.Application.Product.DecreaseproductStockHandler;
using OrderManagement.Application.Product.IncreaseProductStockHandler;

namespace OrderManagement.Api.Controllers.Product;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly ICommandBus _commandBus;

    public ProductController(ICommandBus commandBus)
    {
        _commandBus = commandBus;
    }


    [HttpPost(nameof(CreateProduct))]
    public IActionResult CreateProduct(CreateProductCommand command)
    {
        _commandBus.Send(command);

        return Ok();
    }


    [HttpPost(nameof(ChangeProductPrice))]
    public IActionResult ChangeProductPrice(ChangeProductPriceCommand command)
    {
        _commandBus.Send(command);

        return Ok();
    }


    [HttpPost(nameof(IncreaseProductStock))]
    public IActionResult IncreaseProductStock(IncreaseProductStockCommand command)
    {
        _commandBus.Send(command);

        return Ok();
    }


    [HttpPost(nameof(DecreaseProductStock))]
    public IActionResult DecreaseProductStock(DecreaseProductStockCommand command)
    {
        _commandBus.Send(command);

        return Ok();
    }


    [HttpPost(nameof(ActivateProduct))]
    public IActionResult ActivateProduct(ActivateProductCommand command)
    {
        _commandBus.Send(command);

        return Ok();
    }
}