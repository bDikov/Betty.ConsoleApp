using Betty.Application.Commands;
using Betty.Domain.Interfaces.ModelsAbstraction;
using Moq;

namespace Betty.Application.Tests.Commands
{
    [TestClass]
    public class ListPlayersCommandTests
    {
        [TestMethod]
        public void Execute_WhenCalled_ReturnsListOfPlayers()
        {
            // Arrange
            var session = new GameSession();
            var playerAliceMock = new Mock<IPlayer>();
            playerAliceMock.Setup(p => p.Name).Returns("Alice");
            var playerBobMock = new Mock<IPlayer>();
            playerBobMock.Setup(p => p.Name).Returns("Bob");
            session.AddPlayer(playerAliceMock.Object);
            session.AddPlayer(playerBobMock.Object);

            var command = new ListPlayersCommand();

            // Act
            string result = command.Execute(session);

            // Assert
            Assert.AreEqual("Players: Alice, Bob", result);
        }
    }
}