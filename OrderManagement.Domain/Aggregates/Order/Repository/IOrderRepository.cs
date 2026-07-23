namespace OrderManagement.Domain.Aggregates.Order.Repository
{
    public interface IOrderRepository
    {
        Order Get(Guid id);

        void Save(Order aggregate);

        void Update(Order aggregate);
    }
}