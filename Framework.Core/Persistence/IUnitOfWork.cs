namespace Framework.Core.Domain;

public interface IUnitOfWork
{
    void BeginTransaction();

    void Commit();

    void Rollback();
}