namespace ATM.System.Domain.Accounts;

public record AccountId
{
    public long Value { get; }

    public AccountId(long value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Account Id cannot be negative");
        }

        Value = value;
    }
}