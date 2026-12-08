using ARMS.Core;

namespace ARMS.Tests;

public class FeeServiceTests
{
    private readonly FeeService _service = new();

    [Theory]
    [InlineData(50_000, 15)]
    [InlineData(60_000, 15)]
    [InlineData(60_001, 18)]
    [InlineData(100_000, 18)]
    [InlineData(100_001, 20)]
    [InlineData(145_000, 20)]
    public void TheBandFollowsTheSalary(decimal salary, decimal percent)
    {
        var fee = _service.Calculate(salary);
        Assert.Equal(percent, fee.Percent);
    }

    [Fact]
    public void TheAmountIsTheSalaryTimesThePercent()
    {
        var fee = _service.Calculate(80_000m);
        Assert.Equal(14_400m, fee.Amount);
    }

    [Fact]
    public void ASalaryOfZeroIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _service.Calculate(0m));
    }

    [Fact]
    public void TotalsAddUpAcrossPlacements()
    {
        var placements = new[]
        {
            new Placement("P-1", "A-1", "J-1", "C-1", new DateOnly(2026, 1, 1), 54_000m),
            new Placement("P-2", "A-2", "J-2", "C-2", new DateOnly(2026, 2, 1), 145_000m)
        };

        Assert.Equal(8_100m + 29_000m, _service.Total(placements));
    }
}
