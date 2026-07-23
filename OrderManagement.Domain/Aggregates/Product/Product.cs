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
        if (stock < 0)
            throw new ArgumentException("Stock cannot be negative");


        return new Product(
            id,
            name,
            description,
            price,
            stock);
    }


    public void ChangePrice(Money price)
    {
        Price = price;
    }


    public void IncreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive");


        Stock += quantity;
    }


    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive");


        if (Stock < quantity)
            throw new InvalidOperationException("Not enough stock");


        Stock -= quantity;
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