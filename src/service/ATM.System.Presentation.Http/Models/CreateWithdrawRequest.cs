using System.Diagnostics.CodeAnalysis;

namespace ATM.System.Presentation.Http.Models;

public class CreateWithdrawRequest
{
    [NotNull]
    public required Guid? SessionId { get; set; }

    public decimal Amount { get; set; }
}