namespace ARMS.Core;

public sealed record PlacementFee(decimal AnnualSalary, decimal Percent, decimal Amount);

/// <summary>
/// The agency's fee for a placement, as a percentage of the starting salary. Bands are the
/// agency's own policy, not an industry standard.
/// </summary>
public sealed class FeeService
{
    public PlacementFee Calculate(decimal annualSalary)
    {
        if (annualSalary <= 0)
            throw new ArgumentOutOfRangeException(nameof(annualSalary), "A placement needs a salary.");

        var percent = annualSalary switch
        {
            <= 60_000m => 15m,
            <= 100_000m => 18m,
            _ => 20m
        };

        return new PlacementFee(annualSalary, percent, Math.Round(annualSalary * percent / 100m, 2));
    }

    public decimal Total(IEnumerable<Placement> placements) =>
        placements.Sum(p => Calculate(p.AnnualSalary).Amount);
}
