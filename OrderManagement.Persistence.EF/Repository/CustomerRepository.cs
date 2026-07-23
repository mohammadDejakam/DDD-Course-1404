using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Aggregates.Customer;
using OrderManagement.Domain.Aggregates.Customer.Repository;

namespace OrderManagement.Persistence.Repository;

public class CustomerRepository : ICustomerRepository
{
    private readonly OrderManagementDbContext _context;

    public CustomerRepository(
        OrderManagementDbContext context)
    {
        _context = context;
    }


    public Customer Get(Guid id)
    {
        return _context.Customers
            .First(x => x.Id == id);
    }


    public void Save(Customer customer)
    {
        _context.Customers.Add(customer);
    }

    public void Deactive(Guid id)
    {
        var customer = Get(id);
        customer.Activate();
    }

    public void Delete(Customer customer)
    {
        _context.Customers.Remove(customer);
    }
}