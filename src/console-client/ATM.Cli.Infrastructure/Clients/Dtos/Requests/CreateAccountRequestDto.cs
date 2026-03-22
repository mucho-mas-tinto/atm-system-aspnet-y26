namespace ATM.Cli.Infrastructure.Clients.Dtos.Requests;

public record CreateAccountRequestDto(Guid SessionId, string AccountNumber, string PinCode);