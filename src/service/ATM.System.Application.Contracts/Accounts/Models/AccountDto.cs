namespace ATM.System.Application.Contracts.Accounts.Models;

public record AccountDto(long AccountId, string AccountNumber, string PinCode, decimal Balance);