using FluentAssertions;
using OrderManagement.Domain.Aggregates.Customer;
using Xunit;
namespace OrderManagementTests.CustomerTests;

public class CustomerTests
{
    [Fact]
    public void Create_Should_Create_Valid_Customer()
    {
        // Arrange
        var id = Guid.NewGuid();


        // Act
        var customer = Customer.Create(
            id,
            "Mohammad",
            "Dej",
            new Email("test@test.com"),
            36);


        // Assert
        customer.Id.Should().Be(id);
        customer.Name.Should().Be("Mohammad");
        customer.LastName.Should().Be("Dej");
        customer.Email.Value.Should().Be("test@test.com");
        customer.Age.Should().Be(36);
        customer.IsActive.Should().BeTrue();
    }



    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_Should_Throw_When_Name_Is_Invalid(string name)
    {
        Action action = () =>
            Customer.Create(
                Guid.NewGuid(),
                name,
                "Dej",
                new Email("test@test.com"),
                30);


        action.Should()
            .Throw<ArgumentException>()
            .WithMessage("*name*");
    }



    [Theory]
    [InlineData(17)]
    [InlineData(121)]
    public void Create_Should_Throw_When_Age_Is_Out_Of_Range(int age)
    {
        Action action = () =>
            Customer.Create(
                Guid.NewGuid(),
                "Mohammad",
                "Dej",
                new Email("test@test.com"),
                age);


        action.Should()
            .Throw<ArgumentException>();
    }



    [Fact]
    public void ChangeEmail_Should_Update_Email()
    {
        var customer = CreateCustomer();


        customer.ChangeEmail(
            new Email("new@test.com"));


        customer.Email.Value
            .Should()
            .Be("new@test.com");
    }



    [Fact]
    public void Deactivate_Should_Make_Customer_Inactive()
    {
        var customer = CreateCustomer();


        customer.Deactivate();


        customer.IsActive
            .Should()
            .BeFalse();
    }



    [Fact]
    public void Activate_Should_Make_Customer_Active()
    {
        var customer = CreateCustomer();

        customer.Deactivate();


        customer.Activate();


        customer.IsActive
            .Should()
            .BeTrue();
    }



    private static Customer CreateCustomer()
    {
        return Customer.Create(
            Guid.NewGuid(),
            "Mohammad",
            "Dej",
            new Email("test@test.com"),
            36);
    }
}