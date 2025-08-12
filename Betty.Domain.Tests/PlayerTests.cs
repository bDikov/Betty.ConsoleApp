using Betty.Domain.Interfaces.ModelsAbstraction;
using Moq;

namespace Betty.Domain.Tests;

[TestClass]
public class PlayerTests
{
    private Mock<IGame> _gameMock;
    private IWallet _wallet;
    private IPlayer _player;

    [TestInitialize]
    public void TestInitialize()
    {
        _gameMock = new Mock<IGame>();
        _wallet = new Wallet(100m);

        _player = new Player("Alice", _wallet, _gameMock.Object);
    }

    [TestMethod]
    public void PlaceBet_WhenGameIsLost_ShouldUpdateBalanceCorrectly()
    {
        // Arrange
        decimal betAmount = 10m;
        decimal winAmount = 0m;

        _gameMock.Setup(g => g.Play(betAmount, out winAmount)).Returns("You lost!");

        // Act
        _player.PlaceBet(betAmount);

        // Assert
        Assert.AreEqual(90m, _wallet.Balance);
    }

    [TestMethod]
    public void PlaceBet_WhenGameIsWon_ShouldUpdateBalanceCorrectly()
    {
        // Arrange
        decimal betAmount = 10m;
        decimal winAmount = 20m;
        _gameMock.Setup(g => g.Play(betAmount, out winAmount)).Returns("You won!");

        // Act
        _player.PlaceBet(betAmount);

        // Assert
        Assert.AreEqual(110m, _wallet.Balance);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void PlaceBet_WithInsufficientFunds_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var poorWallet = new Wallet(5m);
        var poorPlayer = new Player("Bob", poorWallet, _gameMock.Object);

        // Act
        poorPlayer.PlaceBet(10m);
    }
}