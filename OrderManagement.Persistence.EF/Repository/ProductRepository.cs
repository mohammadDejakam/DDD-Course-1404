using OrderManagement.Domain.Aggregates.Product;
using OrderManagement.Domain.Aggregates.Product.Repository;

namespace OrderManagement.Persistence.Repository;

public class ProductRepository : IProductRepository
{
    private readonly OrderManagementDbContext _context;

    public ProductRepository(
        OrderManagementDbContext context)
    {
        _context = context;
    }


    public Product Get(Guid id)
    {
        return _context.Products
            .First(x => x.Id == id);
    }


    public void Save(Product product)
    {
        _context.Products.Add(product);
    }

    public void Delete(Product product)
    {
        _context.Products.Remove(product);
    }
}