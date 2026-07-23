using Framework.Core.Bus;

namespace OrderManagement.Domain.Contract.Event;

public class CustomerCreatedEvent : DomainEvent
{
    public CustomerCreatedEvent(Guid customerId)
    {
        CustomerId = customerId;
    }

    public Guid CustomerId { get; private set; }

}