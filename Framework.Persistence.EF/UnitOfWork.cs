using Framework.Core.Domain;
using OrderManagement.Persistence;

namespace Framework.Persistence.EF;

public class UnitOfWork : IUnitOfWork
{
    private readonly OrderManagementDbContext _context;

    public UnitOfWork(OrderManagementDbContext context)
    {
        _context = context;
    }


    public void BeginTransaction()
    {
        _context.Database.BeginTransaction();
    }


    public void Commit()
    {
        _context.SaveChanges();

        _context.Database.CurrentTransaction?.Commit();
    }


    public void Rollback()
    {
        _context.Database.CurrentTransaction?.Rollback();
    }
}