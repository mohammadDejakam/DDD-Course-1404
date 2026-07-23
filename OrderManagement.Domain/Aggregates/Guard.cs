namespace OrderManagement.Domain.Aggregates;

public static class Guard
{
    public static void AgainstNull(
        object value,
        string parameterName)
    {
        if (value is null)
            throw new ArgumentNullException(parameterName);
    }


    public static void AgainstEmpty(
        string value,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                $"{parameterName} cannot be empty.",
                parameterName);
    }

    public static void AgainstEmpty(
        Guid value,
        string parameterName)
    {
        if (value == Guid.Empty)
            throw new ArgumentException(
                $"{parameterName} cannot be empty.",
                parameterName);
    }
    public static void AgainstTooLong(
        string value,
        int maxLength,
        string parameterName)
    {
        if (value.Length > maxLength)
            throw new ArgumentException(
                $"{parameterName} cannot be longer than {maxLength} characters.");
    }


    public static void AgainstOutOfRange(
        int value,
        int min,
        int max,
        string parameterName)
    {
        if (value < min || value > max)
            throw new ArgumentException(
                $"{parameterName} must be between {min} and {max}.");
    }
}