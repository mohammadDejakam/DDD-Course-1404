using Framework.Domain;

namespace OrderManagement.Domain;

public class Money : ValueObject
{
    private readonly decimal _amount;
    private readonly Currency _currency;

    public Money(decimal amount, Currency currency)
    {
        _amount = amount;
        _currency = currency;
    }
    protected override IEnumerable<object> GetEqualityAttribute()
    {
        yield return _amount;
        yield return _currency;
    }
    public decimal Amount => _amount;
    public Currency Currency => _currency;
}