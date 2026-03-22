namespace ATM.Cli.Application.Abstractions.AtmClientUsers.Models;

public record DepositRequest(Guid SessionId, decimal Amount);