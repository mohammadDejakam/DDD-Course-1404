using Framework.Domain;
using OrderManagement.Domain.Contract.Event;

namespace OrderManagement.Domain.Aggregates.Customer;

public class Customer : AggregateRoot<Guid>
{
    private Customer()
    {
    }

    public string Name { get; private set; }
    public string LastName { get; private set; }
    public Email Email { get; private set; }
    public int Age { get; private set; }
    public bool IsActive { get; private set; }

    private Customer(
        Guid id,
        string name,
        string lastName,
        Email email,
        int age) : base(id)
    {
        Name = name;
        LastName = lastName;
        Email = email;
        Age = age;
        IsActive = true;
    }

    public static Customer Create(
        Guid id,
        string name,
        string lastName,
        Email email,
        int age)
    {
        return new Customer(id, name, lastName, email, age);
    }

    public void ChangeEmail(Email email)
    {
        Email = email;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}