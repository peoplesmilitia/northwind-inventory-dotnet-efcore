# Unit Tests

This project contains unit and edge-case tests for the transactional workflows.

## Test Coverage

Each workflow is covered across three core scenarios:

1. **Transaction commit** — verifies that a successful operation persists data
2. **Transaction rollback** — verifies that a failed operation leaves no changes
3. **Concurrency conflict** — verifies that `DbUpdateConcurrencyException` is detected and reported as `ConcurrencyConflict`

Each test validates the `Result<T>` outcome (`IsSuccess` and error `Code`).

## How to Write Tests

Use the shared helpers in `NorthwindTraders.Tests/`:

```csharp
using NorthwindTraders.Tests;

public class MyWorkflowTests
{
    [Fact]
    public async Task MyMethod_WithValidInput_ReturnsSuccess()
    {
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;

        TestHelpers.SeedProduct(context, id: 1, stock: 100);

        var service = new MyService(context);

        var result = await service.MyMethodAsync(...);

        Assert.True(result.IsSuccess);
    }
}
```

## Running Tests

Open **Test Explorer** in Visual Studio (`Test > Test Explorer`, or `Ctrl+E, T`).

* Right-click a workflow namespace under **NorthwindTraders.Tests** (for example, `NorthwindTraders.Tests.<Workflow>`) and choose **Run** to execute its integration tests.
* Right-click the **NorthwindTraders.StudentTests** project and choose **Run Tests** to run only the workflow unit tests.
* Choose **Run All Tests** (`Ctrl+R, A`) at the top of Test Explorer to run all test projects.
* Right-click a single test and choose **Debug** to step through it with a breakpoint in the service method.

## Tips

* Keep each test independent by creating fresh test data per test
* Use descriptive names following the pattern `MethodName_Scenario_ExpectedResult`
* Cover both success and failure paths
* For concurrency tests, use `TestHelpers.CreateSharedSqliteContext()` to create a second context
