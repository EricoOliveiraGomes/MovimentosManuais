namespace MovimentosManuais.CrossCutting.Models;

public sealed class ProductCosifOption
{
    public string ProductCode { get; init; } = string.Empty;

    public string CosifCode { get; init; } = string.Empty;

    public string? Classification { get; init; }

    public string DisplayText { get; init; } = string.Empty;
}
