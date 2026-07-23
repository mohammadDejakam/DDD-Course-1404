using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Aggregates.Customer;
using OrderManagement.Domain.Aggregates.Order;
using OrderManagement.Domain.Aggregates.Product;

namespace OrderManagement.Persistence;

public class OrderManagementDbContext : DbContext
{
    public OrderManagementDbContext(
        DbContextOptions<OrderManagementDbContext> options)
        : base(options)
    {
    }


    public DbSet<Customer> Customers { get; set; }

    public DbSet<Order> Orders { get; set; }

    public DbSet<Product> Products { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(OrderManagementDbContext).Assembly);
    }
}