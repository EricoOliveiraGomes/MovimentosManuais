using MovimentosManuais.CrossCutting.Entities;

namespace MovimentosManuais.Domain.Services;

public interface IManualMovementDomainService
{
    ManualMovement CreateForInsertion(
        int month,
        int year,
        Product? product,
        ProductCosif? productCosif,
        string description,
        decimal? value,
        string userCode,
        DateTime movementDate);
}
