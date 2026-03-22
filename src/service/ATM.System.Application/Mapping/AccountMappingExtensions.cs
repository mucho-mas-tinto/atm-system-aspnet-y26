using ATM.System.Application.Contracts.Accounts.Models;
using ATM.System.Domain.Accounts;

namespace ATM.System.Application.Mapping;

public static class AccountMappingExtensions
{
    public static AccountDto MapToDto(this Account account)
        => new AccountDto(
            account.AccountId?.Value ??
                throw new InvalidOperationException("Account Id wasn't mapped"),
            account.AccountNumber.Value,
            account.PinCode.Value,
            account.Balance.Value);
}