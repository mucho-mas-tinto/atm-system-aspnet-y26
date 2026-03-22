using System.Diagnostics.CodeAnalysis;

namespace ATM.System.Presentation.Http.Models;

public class CreateDepositRequest
{
    [NotNull]
    public required Guid? SessionId { get; set; }

    public decimal Amount { get; set; }
}