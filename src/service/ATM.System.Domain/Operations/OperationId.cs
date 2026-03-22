namespace ATM.System.Domain.Operations;

public readonly record struct OperationId
{
    public long Value { get; }

    public OperationId(long value)
    {
        if (value < 0)
        {
            throw new ArgumentException("OperationId must be greater than zero");
        }

        Value = value;
    }

    public static OperationId Default => new(0);
}