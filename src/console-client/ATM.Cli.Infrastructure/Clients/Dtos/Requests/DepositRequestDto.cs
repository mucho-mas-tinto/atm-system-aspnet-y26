namespace ATM.Cli.Infrastructure.Clients.Dtos.Requests;

public record DepositRequestDto(Guid SessionId, decimal Amount);