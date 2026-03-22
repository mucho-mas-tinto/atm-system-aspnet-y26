using System.ComponentModel.DataAnnotations;

namespace ATM.Cli.Infrastructure.Options;

public class AtmApiOptions
{
    [Required]
    public string BaseUrl { get; set; } = string.Empty;
}