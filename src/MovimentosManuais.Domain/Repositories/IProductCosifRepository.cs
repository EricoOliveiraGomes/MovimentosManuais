using MovimentosManuais.CrossCutting.Entities;

namespace MovimentosManuais.Domain.Repositories;

public interface IProductCosifRepository
{
    Task<IReadOnlyCollection<ProductCosif>> GetByProductCodeAsync(
        string productCode,
        CancellationToken cancellationToken = default);

    Task<ProductCosif?> GetByIdsAsync(
        string productCode,
        string cosifCode,
        CancellationToken cancellationToken = default);
}
