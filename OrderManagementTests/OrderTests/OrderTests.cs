using FluentAssertions;
using OrderManagement.Domain;
using OrderManagement.Domain.Aggregates.Order;
using OrderManagement.Domain.Contract.Dto;


namespace OrderManagement.Tests.OrderTests;

public class OrderTests
{

    [Fact]
    public void CreateOrder_Should_Create_Draft_Order()
    {
        var order = CreateOrder();


        order.Status
            .Should()
            .Be(OrderStatus.Draft);


        order.OrderItems
            .Should()
            .HaveCount(1);
    }



    [Fact]
    public void CreateOrder_Should_Not_Create_Empty_Order()
    {
        Action action = () =>
            Order.CreateOrder(
                Guid.NewGuid(),
                Guid.NewGuid(),
                new List<OrderItemDto>());


        action.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("*at least one item*");
    }



    [Fact]
    public void AddOrderItem_Should_Calculate_Total_Price()
    {
        var order = CreateOrder();


        order.AddOrderItem(
            Guid.NewGuid(),
            2,
            100);


        order.TotalPrice.Amount
            .Should()
            .Be(300);
    }



    [Fact]
    public void Add_Same_Product_Should_Increase_Quantity()
    {
        var productId = Guid.NewGuid();


        var order =
            Order.CreateOrder(
                Guid.NewGuid(),
                Guid.NewGuid(),
                new()
                {
                    new()
                    {
                        ProductId = productId,
                        Quantity = 1,
                        UnitPrice = 100
                    }
                });


        order.AddOrderItem(
            productId,
            2,
            100);


        order.OrderItems
            .Single()
            .Quantity
            .Should()
            .Be(3);
    }



    [Fact]
    public void Checkout_Should_Move_Order_To_PendingPayment()
    {
        var order = CreateOrder();


        order.Checkout();


        order.Status
            .Should()
            .Be(OrderStatus.PendingPayment);
    }



    [Fact]
    public void Ship_Should_Fail_When_Order_Is_Not_Paid()
    {
        var order = CreateOrder();


        Action action = () =>
            order.Ship();


        action.Should()
            .Throw<InvalidOperationException>();
    }



    [Fact]
    public void Paid_Order_Should_Be_Shipped()
    {
        var order = CreateOrder();


        order.Checkout();

        order.MarkAsPaid();

        order.Ship();


        order.Status
            .Should()
            .Be(OrderStatus.Shipped);
    }



    [Fact]
    public void Cancel_Should_Not_Work_For_Shipped_Order()
    {
        var order = CreateOrder();

        order.Checkout();
        order.MarkAsPaid();
        order.Ship();


        Action action = () =>
            order.Cancel();


        action.Should()
            .Throw<InvalidOperationException>();
    }



    private static Order CreateOrder()
    {
        return Order.CreateOrder(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new()
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    Quantity = 1,
                    UnitPrice = 100
                }
            });
    }
}