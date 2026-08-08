using System.ComponentModel;
using PSXMaster.Collection;
using Xunit;

namespace PSXMaster.Tests.Collection;

public class FilteringOperationTests
{
    private static readonly string[] Source = ["ps5", "ps4", "pc", "psp"];

    [Fact]
    public void Execute_ReturnsSourceUntouchedWhenDisabled()
    {
        FilteringOperation<string> operation = new()
        {
            IsEnabled = false,
            CustomFilter = item => item.StartsWith("ps"),
            OrderByFunc = items => items.OrderBy(item => item)
        };

        Assert.Same(Source, operation.Execute(Source));
    }

    [Fact]
    public void Execute_AppliesCustomFilter()
    {
        FilteringOperation<string> operation = new()
        {
            IsEnabled = true,
            CustomFilter = item => item.StartsWith("ps")
        };

        Assert.Equal(["ps5", "ps4", "psp"], operation.Execute(Source));
    }

    [Fact]
    public void Execute_AppliesOrderingAfterFiltering()
    {
        FilteringOperation<string> operation = new()
        {
            IsEnabled = true,
            CustomFilter = item => item.StartsWith("ps"),
            OrderByFunc = items => items.OrderBy(item => item)
        };

        Assert.Equal(["ps4", "ps5", "psp"], operation.Execute(Source));
    }

    [Fact]
    public void Execute_AppliesOrderingWithoutFilter()
    {
        FilteringOperation<string> operation = new()
        {
            IsEnabled = true,
            OrderByFunc = items => items.OrderByDescending(item => item)
        };

        Assert.Equal(["psp", "ps5", "ps4", "pc"], operation.Execute(Source));
    }

    [Fact]
    public void Execute_ReturnsAllItemsWhenEnabledWithoutOperations()
    {
        FilteringOperation<string> operation = new() { IsEnabled = true };

        Assert.Equal(Source, operation.Execute(Source));
    }

    [Fact]
    public void IsEnabled_RaisesPropertyChanged()
    {
        FilteringOperation<string> operation = new();
        List<string?> changed = [];
        ((INotifyPropertyChanged)operation).PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        operation.IsEnabled = true;
        operation.IsEnabled = true;

        Assert.Equal([nameof(FilteringOperation<string>.IsEnabled)], changed);
    }
}
