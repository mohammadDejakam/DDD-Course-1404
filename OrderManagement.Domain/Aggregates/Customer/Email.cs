using System.Text.RegularExpressions;
using Framework.Domain;

namespace OrderManagement.Domain.Aggregates.Customer;

public class Email : ValueObject
{
    private Email() // EF Core
    {
    }

    public string Value { get; private set; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email cannot be empty.");

        if (!Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new ArgumentException("Invalid email address.");

        Value = value.ToLowerInvariant();
    }

    protected override IEnumerable<object> GetEqualityAttribute()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(Email email) => email.Value;
    public static explicit operator Email(string value) => new(value);
}