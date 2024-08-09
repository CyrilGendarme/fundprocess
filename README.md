# FundProcess


## Why this README?
At first, the task may seem simple, but I've tried to accomplish it in a way that showcases certain structures and principles, my ability to produce documentation and code analysis.


## Documentation through the solution
The good amount of comments is always a hot topic.

In general, I choose to focus on the Interfaces and the public (API) classes mostly. Some parts of the documentation may here seems unecessary.

For the test classes, I have just mentionned which business logic classes were tested.


## Testing
**(The test coverage have been implemented with coverlet and reportgenerator frameworks)**

Obviously, we want to test the core business classes/methods.

Besides that, we don't want to test "everything" : some methods are basic uses of well-know and well-tested imported libraries which come with some sort of quality control.

Some elements of the architecture may still require testing. In our case, we are working with a Controller (PerformanceController in FundProcess.Api.Controllers) that we are also going to test.

The PerformanceController class code is very simple and its test is like making the test of the PerformanceCalculator, which obviously is already done. Nevertheless, we don't know what the future of this class might hold. It is always good to already have a dedicated test class implemented.

To match the 65% test coverage minimal criteria, I have added tests for some methods of the Startup and Program classes. I wouldn't have done it at first, but that was necessary to match the criteria.


## High-level File Structure
The project consists of three main components:
- FundProcess.Performance: A class library that contains the core logic.
- FundProcess.Api: A RESTful API that exposes the functionality.
- FundProcess.Performance.Tests and FundProcess.Api.Tests : Unit test libraries backing the core logic and public API libraries.

### Why such a choice?
The file structure is designed to follow a modular approach.
- **Single Responsibility Principle / Separation of Concerns**: By separating the core logic (FundProcess.Performance) from the API layer (FundProcess.Api) and the testing layer (FundProcess.Performance.Tests), we ensure that each module has a single responsibility, enhancing maintainability and testability.
- **Reusability**: The FundProcess.Performance library can be reused across different projects or applications without relying on the API or the specific test implementations.
- **Scalability**: This structure allows the project to scale easily. For example, if more services or features need to be added in the future, they can be integrated without affecting the existing components.


## FundProcess.Performance
This project encapsulates the core business logic for calculating performance

### Design Patterns Implemented
- **Interface Segregation Principle**: By defining a specific interface (IPerformanceCalculator), the implementation and usage of the service are streamlined, avoiding the imposition of methods that are not needed.
- **Dependency Injection**: The PerformanceCalculator class is designed to be injected wherever needed.
- **LINQ Usage**: LINQ is used within the PerformanceCalculator to filter the dataset, optimizing performance thanks to deferred execution.


## FundProcess.Performance.Tests
This project contains unit tests for the FundProcess.Performance library. 

### Design Patterns Implemented
- **Test-Driven Development (TDD)**: These tests could typically have been written based on specifications before the actual implementation.
- **Behavior-Driven Development (BDD)**: The tests are named and organized in a way that describes the behavior of the PerformanceCalculator under different conditions.
- **Arrange-Act-Assert (AAA)**: A separation is made between setup, action and finally verfification stages. The Mocking technique is used to isolate the component under test, ensuring that tests are not dependent on external factors


## FundProcess.Api.Tests
This project contains unit tests for the FundProcess.Api library. 

### Design Patterns Implemented
Same as FundProcess.Performance.Tests


## FundProcess.Api
The API project exposes the performance calculation logic through a RESTful service. This layer serves as the interface between the core logic and external clients.

### Design Patterns
- **Dependency Injection**: Here used to inject the IPerformanceCalculator service into the API endpoint.
- **Model Binding**: The API uses model binding to map JSON requests directly to the PerformanceRequest model.
- **Controller-Action pattern**: Each action method corresponds to a specific HTTP request.
- **Service Lifetime**: The Scoped lifetime for the service ensures that instances are efficiently managed within the scope of a single request. Scoped services are in general choosen in the scenarios involving data access.

### Why Separate Program.cs and Startup.cs?
Program.cs is the entry point of the application and is responsible for configuring and running the host.
Startup.cs is used to configure services and the HTTP request pipeline.