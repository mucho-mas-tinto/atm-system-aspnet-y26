namespace ATM.Cli.Infrastructure.Clients.Dtos.Requests;

public record WithdrawRequestDto(Guid SessionId, decimal Amount);
