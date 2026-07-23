using FluentAssertions;
using OrderManagement.Domain;
using OrderManagement.Domain.Aggregates.Product;


namespace OrderManagement.Tests.ProductTests;

public class ProductTests
{

    [Fact]
    public void Create_Should_Create_Product()
    {
        var product =
            Product.Create(
                Guid.NewGuid(),
                "Laptop",
                "Gaming Laptop",
                new Money(1000, Currency.USD),
                10);


        product.Name.Should().Be("Laptop");
        product.Stock.Should().Be(10);
        product.Price.Amount.Should().Be(1000);
        product.IsActive.Should().BeTrue();
    }



    [Fact]
    public void Create_Should_Not_Allow_Negative_Stock()
    {
        Action action = () =>
            Product.Create(
                Guid.NewGuid(),
                "Laptop",
                "Gaming",
                new Money(1000, Currency.USD),
                -5);


        action.Should()
            .Throw<ArgumentException>()
            .WithMessage("*Stock*");
    }



    [Fact]
    public void IncreaseStock_Should_Add_Product_Quantity()
    {
        var product = CreateProduct();


        product.IncreaseStock(5);


        product.Stock.Should().Be(15);
    }



    [Fact]
    public void IncreaseStock_Should_Throw_When_Quantity_Is_Invalid()
    {
        var product = CreateProduct();


        Action action = () =>
            product.IncreaseStock(0);


        action.Should()
            .Throw<ArgumentException>();
    }



    [Fact]
    public void DecreaseStock_Should_Remove_Quantity()
    {
        var product = CreateProduct();


        product.DecreaseStock(3);


        product.Stock.Should().Be(7);
    }



    [Fact]
    public void DecreaseStock_Should_Not_Allow_Negative_Inventory()
    {
        var product = CreateProduct();


        Action action = () =>
            product.DecreaseStock(20);


        action.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("*Not enough stock*");
    }



    [Fact]
    public void ChangePrice_Should_Update_Price()
    {
        var product = CreateProduct();


        product.ChangePrice(
            new Money(2000, Currency.USD));


        product.Price.Amount
            .Should()
            .Be(2000);
    }



    [Fact]
    public void Deactivate_Should_Disable_Product()
    {
        var product = CreateProduct();


        product.Deactivate();


        product.IsActive.Should().BeFalse();
    }



    private static Product CreateProduct()
    {
        return Product.Create(
            Guid.NewGuid(),
            "Laptop",
            "Gaming",
            new Money(1000, Currency.USD),
            10);
    }
}