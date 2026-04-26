using MovimentosManuais.CrossCutting.Models;

namespace MovimentosManuais.Application.Contracts;

public interface IManualMovementAppService
{
    Task<ManualMovementPageViewModel> LoadPageAsync(
        ManualMovementInputModel? input = null,
        bool editingEnabled = false,
        CancellationToken cancellationToken = default);

    Task<long> IncludeAsync(
        ManualMovementInputModel input,
        string userCode,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ProductCosifOption>> GetCosifsByProductAsync(
        string productCode,
        CancellationToken cancellationToken = default);
}
