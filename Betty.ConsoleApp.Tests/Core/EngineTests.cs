using Betty.Application;
using Betty.Application.Common;
using Betty.Application.Interfaces;
using Betty.ConsoleApp.Core;
using Betty.Domain.Interfaces.ModelsAbstraction;
using Moq;

namespace Betty.ConsoleApp.Tests.Core
{
    [TestClass]
    public class EngineTests
    {
        private Mock<IReader> _readerMock;
        private Mock<IWriter> _writerMock;
        private Mock<IRequestParser> _parserMock;
        private Mock<IExecutor> _executorMock;
        private Mock<IPlayerFactory> _playerFactoryMock;
        private GameSession _session;
        private Engine _engine;

        [TestInitialize]
        public void TestInitialize()
        {
            _readerMock = new Mock<IReader>();
            _writerMock = new Mock<IWriter>();
            _parserMock = new Mock<IRequestParser>();
            _executorMock = new Mock<IExecutor>();
            _playerFactoryMock = new Mock<IPlayerFactory>();
            _session = new GameSession();

            _engine = new Engine(
                _readerMock.Object,
                _writerMock.Object,
                _parserMock.Object,
                _executorMock.Object,
                _session,
                _playerFactoryMock.Object
            );
        }

        [TestMethod]
        public void Run_WhenUserEntersExit_ShouldStopTheLoop()
        {
            // Arrange
            _readerMock.SetupSequence(r => r.ReadLine())
                .Returns("Alice")
                .Returns(CommandNames.Exit);

            var mockPlayer = new Mock<IPlayer>();

            mockPlayer.Setup(p => p.Name).Returns("Alice");

            mockPlayer.Setup(p => p.GetCurrentBalance()).Returns("Alice your balance is: $0.00");

            _playerFactoryMock.Setup(f => f.CreatePlayer("Alice")).Returns(mockPlayer.Object);

            // Act
            _engine.Run();

            // Assert
            _writerMock.Verify(w => w.WriteLine(It.Is<string>(s => s.Contains("Thank you for playing"))), Times.Once());
        }
        [TestMethod]
        public void Run_WhenCommandIsExecuted_ShouldPrintResultAndBalance()
        {
            // Arrange
            string depositInput = "deposit 100";
            string commandResult = "Your deposit of $100.00 was successful.";
            string balanceResult = "Alice your balance is: $100.00";

            var mockCommand = new Mock<ICommand>();
            var mockPlayer = new Mock<IPlayer>();
            mockPlayer.Setup(p => p.Name).Returns("Alice");
            mockPlayer.Setup(p => p.GetCurrentBalance()).Returns(balanceResult);

            _readerMock.SetupSequence(r => r.ReadLine())
                .Returns("Alice")
                .Returns(depositInput)
                .Returns(CommandNames.Exit);

            _parserMock.Setup(p => p.Parse(depositInput)).Returns(mockCommand.Object);
            _executorMock.Setup(e => e.Execute(mockCommand.Object, _session)).Returns(commandResult);
            _playerFactoryMock.Setup(f => f.CreatePlayer("Alice")).Returns(mockPlayer.Object);

            // Act
            _engine.Run();

            // Assert
            _writerMock.Verify(w => w.WriteLine(commandResult), Times.Once());

            // THE FIX IS HERE: We now correctly expect the balance to be written twice.
            _writerMock.Verify(w => w.WriteLine(balanceResult), Times.Exactly(2));
        }
    }
}