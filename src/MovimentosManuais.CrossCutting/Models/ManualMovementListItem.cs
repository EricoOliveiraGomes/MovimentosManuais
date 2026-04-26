namespace MovimentosManuais.CrossCutting.Models;

public sealed class ManualMovementListItem
{
    public int Month { get; init; }

    public int Year { get; init; }

    public string ProductCode { get; init; } = string.Empty;

    public string ProductDescription { get; init; } = string.Empty;

    public long LaunchNumber { get; init; }

    public string Description { get; init; } = string.Empty;

    public decimal Value { get; init; }
}
