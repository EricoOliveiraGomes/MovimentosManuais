namespace MovimentosManuais.CrossCutting.Entities;

public sealed class ProductCosif
{
    public string ProductCode { get; init; } = string.Empty;

    public string CosifCode { get; init; } = string.Empty;

    public string? Classification { get; init; }

    public string? Status { get; init; }
}
