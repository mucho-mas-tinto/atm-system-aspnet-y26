using System.ComponentModel.DataAnnotations;

namespace ATM.System.Infrastructure.Persistence.Options;

public class PostgresOptions
{
    [Required]
    public string Host { get; set; } = string.Empty;

    [Range(1, 65535)]
    public long Port { get; set; }

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Database { get; set; } = string.Empty;

    public string ConnectionString =>
        $"Host={Host};Port={Port};Username={Username};Password={Password};Database={Database};";
}