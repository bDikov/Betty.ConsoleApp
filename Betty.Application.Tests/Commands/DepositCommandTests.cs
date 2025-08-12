using Betty.Application.Commands;
using Betty.Domain.Interfaces.ModelsAbstraction;
using Moq;

namespace Betty.Application.Tests.Commands;

[TestClass]
public class DepositCommandTests
{
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Constructor_WithNegativeAmount_ShouldThrowArgumentException()
    {
        // Act
        new DepositCommand(-100);
    }

    [TestMethod]
    public void Execute_WhenPlayerExists_CallsPlayerDepositMethod()
    {
        // Arrange
        var playerMock = new Mock<IPlayer>();
        var session = new GameSession();
        session.AddPlayer(playerMock.Object);
        var command = new DepositCommand(50);

        // Act
        command.Execute(session);

        // Assert
        // Verify that the Deposit method on our mock player was called exactly once with the correct amount.
        playerMock.Verify(p => p.Deposit(50), Times.Once());
    }
}