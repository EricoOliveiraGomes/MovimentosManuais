using MovimentosManuais.CrossCutting.Entities;

namespace MovimentosManuais.Domain.Repositories;

public interface IProductRepository
{
    Task<IReadOnlyCollection<Product>> GetActiveProductsAsync(CancellationToken cancellationToken = default);

    Task<Product?> GetByCodeAsync(string productCode, CancellationToken cancellationToken = default);
}
