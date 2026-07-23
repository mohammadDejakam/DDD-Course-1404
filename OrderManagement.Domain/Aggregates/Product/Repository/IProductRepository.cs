namespace OrderManagement.Domain.Aggregates.Product.Repository;

public interface IProductRepository
{
    Product Get(Guid id);


    void Save(Product product);


    void Update(Product product);


    void Delete(Product product);
}