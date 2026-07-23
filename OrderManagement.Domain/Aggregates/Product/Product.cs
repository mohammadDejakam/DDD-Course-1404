using Framework.Domain;

namespace OrderManagement.Domain.Aggregates.Product;

public class Product : AggregateRoot<Guid>
{
    private Product()
    {
    }


    private Product(
        Guid id,
        string name,
        string description,
        Money price,
        int stock) : base(id)
    {
        ValidateName(name);

        Guard.AgainstNull(price, nameof(price));

        if (stock < 0)
            throw new ArgumentException(
                "Stock cannot be negative.",
                nameof(stock));


        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        IsActive = true;
    }


    public string Name { get; private set; }

    public string Description { get; private set; }

    public Money Price { get; private set; }

    public int Stock { get; private set; }

    public bool IsActive { get; private set; }



    public static Product Create(
        Guid id,
        string name,
        string description,
        Money price,
        int stock)
    {
        if (id == Guid.Empty)
            throw new ArgumentException(
                "Product id cannot be empty.");


        return new Product(
            id,
            name,
            description,
            price,
            stock);
    }



    public void ChangePrice(Money price)
    {
        EnsureActive();

        Guard.AgainstNull(
            price,
            nameof(price));


        Price = price;
    }



    public void IncreaseStock(int quantity)
    {
        EnsureActive();


        if (quantity <= 0)
            throw new ArgumentException(
                "Quantity must be greater than zero.");


        Stock += quantity;
    }



    public void DecreaseStock(int quantity)
    {
        EnsureActive();


        if (quantity <= 0)
            throw new ArgumentException(
                "Quantity must be greater than zero.");


        if (Stock < quantity)
            throw new InvalidOperationException(
                "Not enough stock available.");


        Stock -= quantity;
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



    public void UpdateDescription(string description)
    {
        EnsureActive();

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException(
                "Description cannot be empty.");


        if(description.Length > 1000)
            throw new ArgumentException(
                "Description is too long.");


        Description = description;
    }



    private void EnsureActive()
    {
        if (!IsActive)
            throw new InvalidOperationException(
                "Inactive product cannot be modified.");
    }



    private static void ValidateName(string name)
    {
        Guard.AgainstEmpty(
            name,
            nameof(name));


        Guard.AgainstTooLong(
            name,
            200,
            nameof(name));
    }
}