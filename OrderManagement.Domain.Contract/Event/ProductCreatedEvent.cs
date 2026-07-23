namespace OrderManagement.Domain.Contract.Event;

public record ProductCreatedEvent(
    Guid ProductId)
{
}