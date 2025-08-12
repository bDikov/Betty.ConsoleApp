using Betty.Domain.Interfaces;
using Moq;

namespace Betty.Domain.Tests;

[TestClass]
public class GameTests
{
    private Mock<IRandomNumberGenerator> _rngMock;
    private Mock<IWinCalculator> _winCalculatorMock;
    private GameRules _rules;

    [TestInitialize]
    public void TestInitialize()
    {
        _rngMock = new Mock<IRandomNumberGenerator>();
        _winCalculatorMock = new Mock<IWinCalculator>();
        var outcomes = new List<GameOutcome>
        {
            new GameOutcome("Loss", 50, 0, 0, "Loss message"),
            new GameOutcome("Win", 50, 1, 2, "Win message")
        };
        _rules = new GameRules(minimumBet: 1, maximumBet: 10, outcomes);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Play_WithBetAmountAboveMaximum_ShouldThrowArgumentException()
    {
        // Arrange
        var game = new Game(_rules, _rngMock.Object, _winCalculatorMock.Object);
        decimal betAmount = 11m; // Above the maximum of $10

        // Act
        game.Play(betAmount, out _);
    }

    [TestMethod]
    public void Play_WhenRngRollsLoss_ShouldNotCallWinCalculator()
    {
        // Arrange
        // Force the RNG to return 25, which falls into the "Loss" category (1-50)
        _rngMock.Setup(r => r.Next(1, 101)).Returns(25);
        var game = new Game(_rules, _rngMock.Object, _winCalculatorMock.Object);

        // Act
        decimal winAmount;
        game.Play(5m, out winAmount);

        // Assert
        // Verify that the win calculator was NEVER called.
        _winCalculatorMock.Verify(c => c.CalculateWinAmount(It.IsAny<GameOutcome>(), It.IsAny<decimal>(), It.IsAny<IRandomNumberGenerator>()), Times.Never());
        Assert.AreEqual(0, winAmount); // Win amount for a loss should be 0.
    }
}