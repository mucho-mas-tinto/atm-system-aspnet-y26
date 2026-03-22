namespace ATM.Cli.Application.Abstractions.AtmClientUsers.Models;

public record UserLoginRequest(string AccountNumber, string PinCode);