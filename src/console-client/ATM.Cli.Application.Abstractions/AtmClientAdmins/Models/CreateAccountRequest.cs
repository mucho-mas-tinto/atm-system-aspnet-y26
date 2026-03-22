namespace ATM.Cli.Application.Abstractions.AtmClientAdmins.Models;

public record CreateAccountRequest(Guid SessionId, string AccountNumber, string PinCode);