namespace ATM.Cli.Application.Abstractions.AtmClientUsers.Models;

public record WithdrawRequest(Guid SessionId, decimal Amount);