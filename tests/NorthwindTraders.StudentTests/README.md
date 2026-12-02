# Student Tests

This project is where your team writes unit tests for your transactional workflows.

## Requirements

Each student writes **three tests** for their own workflow, one per case (rubric row A2):

1. **Transaction commit** -- verify that a successful operation persists data
2. **Transaction rollback** -- verify that a failed operation leaves no changes
3. **Concurrency conflict** -- verify that `DbUpdateConcurrencyException` is detected and reported as `ConcurrencyConflict`

A test counts only if it covers commit, rollback or conflict; one count per case. Check the
`Result<T>` (`IsSuccess`, the error `Code`) inside these three tests. Your workflow page's
"Write your own three tests" step gives an example name for each case.

## How to Write Tests

Use the same patterns as the instructor tests in `NorthwindTraders.Tests/`:

```csharp
using NorthwindTraders.Tests; // For TestHelpers

public class MyWorkflowTests
{
    [Fact]
    public async Task MyMethod_WithValidInput_ReturnsSuccess()
    {
        // Arrange -- use TestHelpers.CreateSqliteTestDbContext() for transaction tests
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;

        // Seed test data
        TestHelpers.SeedProduct(context, id: 1, stock: 100);

        // Create service
        var service = new MyService(context);

        // Act
        var result = await service.MyMethodAsync(...);

        // Assert
        Assert.True(result.IsSuccess);
    }
}
```

## Running Tests

Open **Test Explorer** in Visual Studio (`Test > Test Explorer`, or `Ctrl+E, T`).

- Right-click your workflow's namespace under **NorthwindTraders.Tests** (for example
  `NorthwindTraders.Tests.<YourWorkflow>`) and choose **Run** to run the instructor tests for your workflow.
- Right-click the **NorthwindTraders.StudentTests** project and choose **Run Tests** to run only
  the student tests (the tests you and your teammates wrote).
- Choose **Run All Tests** (`Ctrl+R, A`) at the top of Test Explorer to run every test, instructor
  and student.
- Right-click a single test and choose **Debug** to step through it. Put a breakpoint in your
  service method first — that is the quickest way to see what a failing test actually expects.

## Tips

- Each test should be independent -- create fresh test data in every test
- Use descriptive test names: `MethodName_Scenario_ExpectedResult`
- Test both success and failure paths
- For concurrency tests, use `TestHelpers.CreateSharedSqliteContext()` to create a second context
