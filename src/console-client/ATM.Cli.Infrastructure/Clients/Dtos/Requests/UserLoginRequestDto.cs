namespace ATM.Cli.Infrastructure.Clients.Dtos.Requests;

public record UserLoginRequestDto(string AccountNumber, string PinCode);