namespace MovimentosManuais.CrossCutting.Entities;

public sealed class ManualMovement
{
    public int Month { get; set; }

    public int Year { get; set; }

    public long LaunchNumber { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string CosifCode { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime MovementDate { get; set; }

    public string UserCode { get; set; } = string.Empty;

    public decimal Value { get; set; }
}
