using Betty.Application.Commands;
using Betty.Application.Interfaces;
using Moq;

namespace Betty.Application.Tests
{
    [TestClass]
    public class RequestParserTests
    {
        private IRequestParser _parser;
        private Mock<IPlayerFactory> _playerFactoryMock;

        [TestInitialize]
        public void TestInitialize()
        {
            _playerFactoryMock = new Mock<IPlayerFactory>();
            _parser = new RequestParser(_playerFactoryMock.Object);
        }

        [TestMethod]
        public void Parse_ValidDepositCommand_ShouldReturnDepositCommand()
        {
            // Arrange
            string input = "deposit 50.25";

            // Act
            var result = _parser.Parse(input);

            // Assert
            Assert.IsInstanceOfType(result, typeof(DepositCommand));
        }

        [TestMethod]
        public void Parse_ValidAddPlayerCommand_ShouldReturnAddPlayerCommand()
        {
            // Arrange
            string input = "addplayer Alice";

            // Act
            var result = _parser.Parse(input);

            // Assert
            Assert.IsInstanceOfType(result, typeof(AddPlayerCommand));
        }

        [TestMethod]
        [ExpectedException(typeof(NotSupportedException))]
        public void Parse_InvalidCommandName_ShouldThrowNotSupportedException()
        {
            // Arrange
            string input = "flytothemoon";

            // Act
            _parser.Parse(input);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Parse_CommandWithMissingAmount_ShouldThrowArgumentException()
        {
            // Arrange
            string input = "bet";

            // Act
            _parser.Parse(input);
        }
    }
}