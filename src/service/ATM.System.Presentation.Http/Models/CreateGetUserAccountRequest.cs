using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace ATM.System.Presentation.Http.Models;

public class CreateGetUserAccountRequest
{
    public required Guid SessionId { get; set; }

    [NotNull]
    [MinLength(6)]
    [MaxLength(6)]
    public required string? AccountNumber { get; set; }

    [NotNull]
    [MinLength(6)]
    [MaxLength(6)]
    public required string? PinCode { get; set; }
}