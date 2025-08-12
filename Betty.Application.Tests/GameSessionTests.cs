using Betty.Domain.Interfaces.ModelsAbstraction;
using Moq;

namespace Betty.Application.Tests;

[TestClass]
public class GameSessionTests
{
    private GameSession _session;
    private Mock<IPlayer> _playerAliceMock;

    [TestInitialize]
    public void TestInitialize()
    {
        _session = new GameSession();
        _playerAliceMock = new Mock<IPlayer>();
        _playerAliceMock.Setup(p => p.Name).Returns("Alice");
    }

    [TestMethod]
    public void AddPlayer_WithNewPlayer_AddsPlayerAndSetsAsCurrent()
    {
        // Act
        _session.AddPlayer(_playerAliceMock.Object);

        // Assert
        Assert.IsNotNull(_session.CurrentPlayer);
        Assert.AreEqual("Alice", _session.CurrentPlayer.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AddPlayer_WithDuplicateName_ShouldThrowInvalidOperationException()
    {
        // Arrange
        _session.AddPlayer(_playerAliceMock.Object); // Add Alice once

        // Act
        _session.AddPlayer(_playerAliceMock.Object); // Try to add Alice again
    }

    [TestMethod]
    public void SwitchPlayer_WithExistingPlayer_ChangesCurrentPlayer()
    {
        // Arrange
        var playerBobMock = new Mock<IPlayer>();
        playerBobMock.Setup(p => p.Name).Returns("Bob");
        _session.AddPlayer(_playerAliceMock.Object);
        _session.AddPlayer(playerBobMock.Object); // Current player is now Bob

        // Act
        _session.SwitchPlayer("Alice");

        // Assert
        Assert.AreEqual("Alice", _session.CurrentPlayer.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void SwitchPlayer_WithNonExistentPlayer_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        _session.AddPlayer(_playerAliceMock.Object);

        // Act
        _session.SwitchPlayer("Charlie");
    }
}