using ATM.System.Application.Abstractions.Persistence;
using ATM.System.Application.Abstractions.Persistence.Queries;
using ATM.System.Application.Abstractions.Persistence.Repositories;
using ATM.System.Application.Contracts.Accounts.Operations;
using ATM.System.Application.Services;
using ATM.System.Domain.Accounts;
using ATM.System.Domain.Operations;
using ATM.System.Domain.Sessions;
using ATM.System.Domain.ValueObjects;
using Moq;
using Xunit;

namespace ATM.System.Tests;

public class OperationTests
{
    [Fact]
    public async Task DepositMoney_ShouldDeposit()
    {
        // Arrange
        var accountNumber = new AccountNumber("000000");
        var sessionId = Guid.NewGuid();
        var userSession = new Session(sessionId, new SessionInfo.UserSessionInfo(accountNumber));

        var account = new Account(accountNumber, new PinCode("123456"));
        decimal initialBalance = account.Balance.Value;
        decimal depositAmount = 10000;
        decimal expectedBalance = initialBalance + depositAmount;

        Mock<IPersistenceContext> contextMock = CreateContextMock(userSession, account);
        var accountService = new AccountService(contextMock.Object);
        var request = new DepositMoney.Request(sessionId, depositAmount);

        // Act
        DepositMoney.Response result = await accountService.DepositMoney(request, CancellationToken.None);

        // Assert
        Assert.IsType<DepositMoney.Response.Success>(result);
        Assert.Equal(expectedBalance, account.Balance.Value);
    }

    [Fact]
    public async Task WithdrawMoney_ShouldWithdraw()
    {
        // Arrange
        var accountNumber = new AccountNumber("000000");
        var sessionId = Guid.NewGuid();
        var userSession = new Session(sessionId, new SessionInfo.UserSessionInfo(accountNumber));

        var account = new Account(new AccountId(0), accountNumber, new PinCode("123456"), new Money(1000));
        decimal initialBalance = account.Balance.Value;
        decimal withdrawAmount = 100;
        decimal expectedBalance = initialBalance - withdrawAmount;

        Mock<IPersistenceContext> contextMock = CreateContextMock(userSession, account);
        var accountService = new AccountService(contextMock.Object);
        var request = new WithdrawMoney.Request(sessionId, withdrawAmount);

        // Act
        WithdrawMoney.Response result = await accountService.WithdrawMoney(request, CancellationToken.None);

        // Assert
        Assert.IsType<WithdrawMoney.Response.Success>(result);
        Assert.Equal(expectedBalance, account.Balance.Value);
    }

    [Fact]
    public async Task WithdrawMoney_InsufficientFunds_ShouldFail()
    {
        // Arrange
        var accountNumber = new AccountNumber("000000");
        var sessionId = Guid.NewGuid();
        var userSession = new Session(sessionId, new SessionInfo.UserSessionInfo(accountNumber));

        var account = new Account(new AccountId(0), accountNumber, new PinCode("123456"), new Money(1000));
        decimal withdrawAmount = 1001;

        Mock<IPersistenceContext> contextMock = CreateContextMock(userSession, account);
        var accountService = new AccountService(contextMock.Object);
        var request = new WithdrawMoney.Request(sessionId, withdrawAmount);

        // Act
        WithdrawMoney.Response? result;
        try
        {
            result = await accountService.WithdrawMoney(request, CancellationToken.None);
        }
        catch (ArgumentException)
        {
            return;
        }

        // Assert
        Assert.IsType<WithdrawMoney.Response.Failure>(result);
    }

    private static Mock<IPersistenceContext> CreateContextMock(Session session, Account account)
    {
        var sessionRepositoryMock = new Mock<ISessionRepository>();
        var accountRepositoryMock = new Mock<IAccountRepository>();
        var operationRepositoryMock = new Mock<IOperationRepository>();

        sessionRepositoryMock
            .Setup(repo => repo
                .QueryAsync(It.IsAny<SessionQuery>(), It.IsAny<CancellationToken>()))
            .Returns(ToAsyncEnumerable(session));

        accountRepositoryMock
            .Setup(repo => repo
                .QueryAsync(It.IsAny<AccountQuery>(), It.IsAny<CancellationToken>()))
            .Returns(ToAsyncEnumerable(account));

        operationRepositoryMock
            .Setup(repo => repo
                .AddAsync(It.IsAny<IReadOnlyCollection<Operation>>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        accountRepositoryMock
            .Setup(repo => repo
                .UpdateAsync(It.IsAny<IReadOnlyCollection<Account>>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var contextMock = new Mock<IPersistenceContext>();
        contextMock.Setup(c => c.Sessions).Returns(sessionRepositoryMock.Object);
        contextMock.Setup(c => c.Accounts).Returns(accountRepositoryMock.Object);
        contextMock.Setup(c => c.Operations).Returns(operationRepositoryMock.Object);

        return contextMock;
    }

    private static async IAsyncEnumerable<T> ToAsyncEnumerable<T>(params T[] items)
    {
        foreach (T item in items)
        {
            yield return item;
        }

        await Task.CompletedTask;
    }
}