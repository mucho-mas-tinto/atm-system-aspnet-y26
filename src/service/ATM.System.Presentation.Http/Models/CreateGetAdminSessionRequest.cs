using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace ATM.System.Presentation.Http.Models;

public class CreateGetAdminSessionRequest
{
    [NotNull]
    [MinLength(11)]
    [MaxLength(11)]
    public required string? Password { get; set; }
}