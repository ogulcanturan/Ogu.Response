using Ogu.Response;
using Ogu.Response.Abstractions;

namespace Unit.Tests.Response.Abstractions;

public class ValidatedTests
{
    [Fact]
    public void AddFailureAccumulatesFailuresBeforeTheErrorTakesASnapshot()
    {
        var input = new Implementation(null);
        var empty = input.Failures;
        var first = new ValidationFailure("StartTime", "Start time is invalid");
        var second = new ValidationFailure("EndTime", "End time overlaps the next shift");

        Assert.Same(Array.Empty<ValidationFailure>(), empty);
        input.AddFailure(first);
        var view = input.Failures;
        var error = Error.Validation(view);
        input.AddFailure(second);

        Assert.Empty(empty);
        Assert.True(input.HasFailed);
        Assert.Same(view, input.Failures);
        Assert.Equal(new[] { first, second }, view);
        Assert.Same(first, Assert.Single(error.ValidationFailures));
        Assert.Throws<NotSupportedException>(() => ((IList<ValidationFailure>)view).Clear());
    }

    [Fact]
    public void Constructor_WhenCalled_WithValidationFailures_InitializesCorrectly()
    {
        var implementation = new Implementation(
            [
                new ValidationFailure("Id", "Id is required."),
                new ValidationFailure("ProductId", "ProductId is required.")
            ]
        );

        // Assert
        Assert.NotNull(implementation.Failures);
        Assert.Equal(2, implementation.Failures.Count);
        Assert.True(implementation.HasFailed);
    }

    [Fact]
    public void Constructor_WhenCalled_WithEmptyValidationFailures_InitializesCorrectly()
    {
        var implementation = new Implementation([]);

        // Assert
        Assert.NotNull(implementation.Failures);
        Assert.Empty(implementation.Failures);
        Assert.False(implementation.HasFailed);
    }

    [Fact]
    public void Constructor_WhenCalled_WithNullValidationFailures_InitializesCorrectly()
    {
        IReadOnlyList<ValidationFailure>? failures = null;

        var implementation = new Implementation(failures);

        // Assert
        Assert.NotNull(implementation.Failures);
        Assert.Empty(implementation.Failures);
        Assert.False(implementation.HasFailed);
    }

    private class Implementation(IReadOnlyList<ValidationFailure>? failures) : Validated(failures);
}