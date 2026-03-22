namespace ATM.Cli.Infrastructure.Clients.Dtos.Responses;

public record CreateAccountResponseDto(long AccountId, string AccountNumber, string PinCode, decimal Balance);