namespace ATM.System.Domain.Accounts;

public readonly record struct AccountNumber
{
    public string Value { get; }

    public AccountNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Account Number cannot be null");
        }

        Value = value;
    }
}