namespace Mollie.Api.Models.Settlement.Response;

public record SettlementPeriodCostsRate {
    /// <summary>
    /// An amount object describing the fixed costs. Null for pass-through fees.
    /// </summary>
	public required Amount? Fixed { get; set; }

    /// <summary>
    /// A string describing the variable costs as a percentage. Null for pass-through fees.
    /// </summary>
	public string? Percentage { get; set; }
}
