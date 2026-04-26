using MovimentosManuais.CrossCutting.Models;

namespace MovimentosManuais.Application.Contracts;

public sealed class ManualMovementPageViewModel
{
    public ManualMovementInputModel Input { get; init; } = new();

    public IReadOnlyCollection<ProductOption> Products { get; init; } = Array.Empty<ProductOption>();

    public IReadOnlyCollection<ProductCosifOption> Cosifs { get; init; } = Array.Empty<ProductCosifOption>();

    public IReadOnlyCollection<ManualMovementListItem> Movements { get; init; } = Array.Empty<ManualMovementListItem>();

    public bool EditingEnabled { get; init; }

    public bool IsPeriodFilterApplied { get; init; }

    public string? ActivePeriodLabel =>
        IsPeriodFilterApplied && Input.Month.HasValue && Input.Year.HasValue
            ? $"{Input.Month:00}/{Input.Year:0000}"
            : null;
}
