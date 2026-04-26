using MovimentosManuais.CrossCutting.Entities;
using MovimentosManuais.CrossCutting.Models;

namespace MovimentosManuais.Domain.Repositories;

public interface IManualMovementRepository
{
    Task<IReadOnlyCollection<ManualMovementListItem>> GetManualMovementsAsync(
        int? month = null,
        int? year = null,
        CancellationToken cancellationToken = default);

    Task<long> AddAsync(ManualMovement movement, CancellationToken cancellationToken = default);
}
