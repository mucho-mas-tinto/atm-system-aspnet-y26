using System.Diagnostics.CodeAnalysis;

namespace ATM.System.Presentation.Http.Models;

public class CreateCheckBalanceRequest
{
    [NotNull]
    public required Guid? SessionId { get; set; }
}