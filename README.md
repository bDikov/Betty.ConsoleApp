Betty Casino Console App
A robust and well-architected console-based casino simulation application built with .NET. This project serves as a demonstration of Clean Architecture principles, Domain-Driven Design (DDD), and modern C# development practices.

✨ Features
Player Wallet Management: Deposit and withdraw funds from your personal wallet.

Betting Game: Play a simple, configurable slot-style game of chance.

Multi-Player Support: The application supports multiple players in a single session, each with their own separate wallet.

Session Management: Add new players and switch between active players seamlessly.

Command-Based Interface: Interact with the application using simple, intuitive text commands.

🏗️ Architecture
This solution is built using Clean Architecture principles to create a decoupled, maintainable, and highly testable system. The dependencies are strictly controlled to flow inwards, ensuring the core business logic is independent of any UI or infrastructure concerns.

The solution is divided into four main projects:

1. Betty.Domain
This is the core of the application. It contains the enterprise business logic and domain models (Player, Wallet, Game, GameRules). It has zero dependencies on any other project in the solution.

2. Betty.Application
This layer contains the application-specific business logic. It orchestrates the domain models to perform use cases, such as placing a bet or adding a player. It defines the interfaces for infrastructure concerns and uses the Command Pattern to encapsulate application actions.

3. Betty.Infrastructure
This project contains the concrete implementations for external concerns defined by the Application layer's interfaces. This includes services for writing to the console (ConsoleWriter), generating random numbers, and creating domain objects (PlayerFactory).

4. Betty.ConsoleApp
This is the final, executable layer. Its primary responsibilities are to act as the Composition Root (configuring the Dependency Injection container) and to host and run the main application Engine.

🛠️ Technology Stack
.NET 6 (or newer)

Microsoft.Extensions.DependencyInjection: The modern, built-in DI container.

MSTest: For unit and integration testing.

Moq: For mocking dependencies in unit tests.

🚀 Setup and Running the Project
Clone the Repository:

git clone <your-repository-url>

Open in Visual Studio:
Open the Betty.sln solution file in Visual Studio 2022.

Restore Dependencies:
The .NET dependencies and NuGet packages should restore automatically. If not, right-click on the solution in the Solution Explorer and select "Restore NuGet Packages".

Set Startup Project:
Right-click on the Betty.ConsoleApp project in the Solution Explorer and select Set as Startup Project.

Run the Application:
Press the Start button (the green play arrow) or F5 to build and run the application.

✅ Running the Tests
The solution includes comprehensive unit and integration test suites to ensure code quality and correctness.

Open the Test Explorer:
In Visual Studio, go to Test -> Test Explorer.

Run All Tests:
In the Test Explorer window, click the Run All Tests In View button (the double green play arrow).

All tests in the Betty.Domain.Tests, Betty.Application.Tests, Betty.ConsoleApp.Tests, and Betty.Integration.Tests projects will be executed.

🎮 Example Usage
Welcome to the Betty Casino!
Please, enter your name to begin: Alice

Welcome, Alice! Let's play.
Alice your balance is: $0.00
-----------------------------------------

Please, submit action: deposit 100
Your deposit of $100.00 was successful.
Alice your balance is: $100.00

Please, submit action: bet 10
Congrats - you won $18.50!
Alice your balance is: $108.50

Please, submit action: exit

Thank you for playing. Goodbye!
