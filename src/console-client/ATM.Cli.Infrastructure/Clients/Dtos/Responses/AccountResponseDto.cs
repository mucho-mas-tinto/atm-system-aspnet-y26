namespace ATM.Cli.Infrastructure.Clients.Dtos.Responses;

public record AccountResponseDto(string AccountNumber, string PinCode, decimal Balance);