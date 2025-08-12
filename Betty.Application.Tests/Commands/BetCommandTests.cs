using Betty.Application.Commands;
using Betty.Domain.Interfaces.ModelsAbstraction;
using Moq;

namespace Betty.Application.Tests.Commands;

[TestClass]
public class BetCommandTests
{
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Constructor_WithZeroAmount_ShouldThrowArgumentException()
    {
        // Act
        new BetCommand(0);
    }

    [TestMethod]
    public void Execute_WhenPlayerExists_CallsPlayerPlaceBetMethod()
    {
        // Arrange
        var playerMock = new Mock<IPlayer>();
        var session = new GameSession();
        session.AddPlayer(playerMock.Object);
        var command = new BetCommand(10);

        // Act
        command.Execute(session);

        // Assert
        playerMock.Verify(p => p.PlaceBet(10), Times.Once());
    }
}