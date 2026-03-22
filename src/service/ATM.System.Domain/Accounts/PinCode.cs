namespace ATM.System.Domain.Accounts;

public readonly record struct PinCode(string Value)
{
    private const long PinCodeLength = 6;

    public bool IsValid => Value.Length == PinCodeLength;
}