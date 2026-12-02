using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using NorthwindTraders.Web.Services;

namespace NorthwindTraders.Tests.Infrastructure;

/// <summary>
/// Tests for the PRE-BUILT reset (Services/ResetDataService.cs). Not graded, not a workflow:
/// they pass on the starter and must keep passing.
/// </summary>
public class ResetDataServiceTests
{
    private sealed class TestEnvironment(string name) : IWebHostEnvironment
    {
        public string EnvironmentName { get; set; } = name;
        public string ApplicationName { get; set; } = "NorthwindTraders.Web";
        public string WebRootPath { get; set; } = string.Empty;
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = string.Empty;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    [Fact]
    public async Task ResetAsync_AfterNewRows_RestoresSeedAndNextIdsStartAgain()
    {
        // Arrange: add two orders and a payment, as if workflows had run
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        context.Orders.Add(new Order { CustomerId = 1, OrderDate = DateTime.UtcNow });
        context.Orders.Add(new Order { CustomerId = 1, OrderDate = DateTime.UtcNow });
        context.Payments.Add(new Payment { OrderId = 7, Amount = 1.00m, PaymentDate = DateTime.UtcNow });
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        // Act
        var result = await new ResetDataService(context, new TestEnvironment("Development")).ResetAsync();

        // Assert: the seed is back, and the next IDs are the ones the stories use
        Assert.True(result.IsSuccess, string.Join(", ", result.Errors.Select(e => e.Message)));
        Assert.Equal(15, await context.Orders.CountAsync());
        Assert.Equal(6, await context.Payments.CountAsync());
        var order = new Order { CustomerId = 1, OrderDate = DateTime.UtcNow };
        context.Orders.Add(order);
        var payment = new Payment { OrderId = 7, Amount = 1.00m, PaymentDate = DateTime.UtcNow };
        context.Payments.Add(payment);
        await context.SaveChangesAsync();
        Assert.Equal(16, order.Id);
        Assert.Equal(7, payment.Id);
    }

    [Fact]
    public async Task ResetAsync_OutsideDevelopment_ReturnsFailureAndChangesNothing()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        context.Orders.Add(new Order { CustomerId = 1, OrderDate = DateTime.UtcNow });
        await context.SaveChangesAsync();

        // Act
        var result = await new ResetDataService(context, new TestEnvironment("Production")).ResetAsync();

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == "ResetNotAllowed");
        Assert.Equal(16, await context.Orders.CountAsync());
    }
}
