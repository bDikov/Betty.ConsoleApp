using Betty.Application.Interfaces;
using Moq;

namespace Betty.Application.Tests;

[TestClass]
public class ExecutorTests
{
    [TestMethod]
    public void Execute_GivenAnyCommand_ShouldCallExecuteOnTheCommand()
    {
        // Arrange
        var commandMock = new Mock<ICommand>();
        var session = new GameSession();
        var executor = new Executor();

        // Act
        executor.Execute(commandMock.Object, session);

        // Assert
        // We just need to verify that the command's own Execute method was called.
        commandMock.Verify(c => c.Execute(session), Times.Once());
    }
}