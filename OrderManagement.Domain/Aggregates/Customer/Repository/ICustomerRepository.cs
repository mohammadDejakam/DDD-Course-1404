namespace OrderManagement.Domain.Aggregates.Customer.Repository;

public interface ICustomerRepository
{
    Aggregates.Customer.Customer Get(Guid id);

    void Save(Aggregates.Customer.Customer customer);
    void Deactive(Guid id);
}