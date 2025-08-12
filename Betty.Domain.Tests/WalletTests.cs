namespace Betty.Domain.Tests;

[TestClass]
public class WalletTests
{
    [TestMethod]
    public void Add_WithPositiveAmount_ShouldIncreaseBalance()
    {
        // Arrange
        var wallet = new Wallet(100m);

        // Act
        wallet.Add(50m);

        // Assert
        Assert.AreEqual(150m, wallet.Balance);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Add_WithNegativeAmount_ShouldThrowArgumentException()
    {
        // Arrange
        var wallet = new Wallet(100m);

        // Act
        wallet.Add(-50m);
    }

    [TestMethod]
    public void Subtract_WithValidAmount_ShouldDecreaseBalance()
    {
        // Arrange
        var wallet = new Wallet(100m);

        // Act
        wallet.Subtract(30m);

        // Assert
        Assert.AreEqual(70m, wallet.Balance);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Subtract_WithZeroAmount_ShouldThrowArgumentException()
    {
        // Arrange
        var wallet = new Wallet(100m);

        // Act
        wallet.Subtract(0);
    }
}