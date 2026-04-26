namespace MovimentosManuais.CrossCutting.Entities;

public sealed class Product
{
    public string Code { get; init; } = string.Empty;

    public string? Description { get; init; }

    public string? Status { get; init; }
}
