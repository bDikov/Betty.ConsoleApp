using Betty.Application.Commands;
using Betty.Domain.Interfaces.ModelsAbstraction;
using Moq;

namespace Betty.Application.Tests.Commands;

[TestClass]
public class WithdrawCommandTests
{
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Constructor_WithNegativeAmount_ShouldThrowArgumentException()
    {
        // Act
        new WithdrawCommand(-100);
    }

    [TestMethod]
    public void Execute_WhenPlayerExists_CallsPlayerWithdrawMethod()
    {
        // Arrange
        var playerMock = new Mock<IPlayer>();
        var session = new GameSession();
        session.AddPlayer(playerMock.Object);
        var command = new WithdrawCommand(50);

        // Act
        command.Execute(session);

        // Assert
        playerMock.Verify(p => p.Withdraw(50), Times.Once());
    }
}