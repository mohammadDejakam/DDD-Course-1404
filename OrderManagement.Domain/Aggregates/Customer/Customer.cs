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
        Guard.AgainstNull(email, nameof(email));

        ValidateName(name, nameof(name));
        ValidateName(lastName, nameof(lastName));

        Guard.AgainstOutOfRange(
            age,
            18,
            120,
            nameof(age));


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
        if (id == Guid.Empty)
            throw new ArgumentException(
                "Customer id cannot be empty.");


        return new Customer(
            id,
            name,
            lastName,
            email,
            age);
    }


    public void ChangeEmail(Email email)
    {
        Guard.AgainstNull(email, nameof(email));


        if (!IsActive)
            throw new InvalidOperationException(
                "Inactive customer cannot change email.");


        Email = email;
    }


    public void Activate()
    {
        if (IsActive)
            return;


        IsActive = true;
    }


    public void Deactivate()
    {
        if (!IsActive)
            return;


        IsActive = false;
    }


    private static void ValidateName(
        string value,
        string parameterName)
    {
        Guard.AgainstEmpty(value, parameterName);

        Guard.AgainstTooLong(
            value,
            100,
            parameterName);
    }
}