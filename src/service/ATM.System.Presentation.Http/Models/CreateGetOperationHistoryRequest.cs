using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace ATM.System.Presentation.Http.Models;

public class CreateGetOperationHistoryRequest
{
    [NotNull]
    public required Guid? SessionId { get; set; }

    [Range(minimum: 1, maximum: 100)]
    public required int PageSize { get; set; }

    public long? Cursor { get; set; }
}