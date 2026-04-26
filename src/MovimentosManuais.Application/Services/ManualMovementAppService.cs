using MovimentosManuais.Application.Contracts;
using MovimentosManuais.CrossCutting.Entities;
using MovimentosManuais.CrossCutting.Models;
using MovimentosManuais.Domain.Repositories;
using MovimentosManuais.Domain.Services;

namespace MovimentosManuais.Application.Services;

public sealed class ManualMovementAppService(
    IProductRepository productRepository,
    IProductCosifRepository productCosifRepository,
    IManualMovementRepository manualMovementRepository,
    IManualMovementDomainService manualMovementDomainService) : IManualMovementAppService
{
    private readonly IProductRepository _productRepository = productRepository;
    private readonly IProductCosifRepository _productCosifRepository = productCosifRepository;
    private readonly IManualMovementRepository _manualMovementRepository = manualMovementRepository;
    private readonly IManualMovementDomainService _manualMovementDomainService = manualMovementDomainService;

    public async Task<ManualMovementPageViewModel> LoadPageAsync(
        ManualMovementInputModel? input = null,
        bool editingEnabled = false,
        CancellationToken cancellationToken = default)
    {
        input ??= new ManualMovementInputModel();

        var activeProducts = await _productRepository.GetActiveProductsAsync(cancellationToken);
        var productOptions = activeProducts.Select(ToProductOption).ToArray();
        var cosifOptions = string.IsNullOrWhiteSpace(input.ProductCode)
            ? Array.Empty<ProductCosifOption>()
            : (await GetCosifsByProductAsync(input.ProductCode, cancellationToken)).ToArray();

        var (monthFilter, yearFilter) = ResolvePeriodFilter(input);
        var movements = await _manualMovementRepository.GetManualMovementsAsync(
            monthFilter,
            yearFilter,
            cancellationToken);

        return new ManualMovementPageViewModel
        {
            Input = input,
            Products = productOptions,
            Cosifs = cosifOptions,
            Movements = movements,
            EditingEnabled = editingEnabled,
            IsPeriodFilterApplied = monthFilter.HasValue && yearFilter.HasValue
        };
    }

    public async Task<long> IncludeAsync(
        ManualMovementInputModel input,
        string userCode,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByCodeAsync(input.ProductCode, cancellationToken);
        var productCosif = await _productCosifRepository.GetByIdsAsync(
            input.ProductCode,
            input.CosifCode,
            cancellationToken);

        var movement = _manualMovementDomainService.CreateForInsertion(
            input.Month ?? 0,
            input.Year ?? 0,
            product,
            productCosif,
            input.Description,
            input.Value,
            userCode,
            DateTime.Now);

        return await _manualMovementRepository.AddAsync(movement, cancellationToken);
    }

    public async Task<IReadOnlyCollection<ProductCosifOption>> GetCosifsByProductAsync(
        string productCode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productCode))
        {
            return Array.Empty<ProductCosifOption>();
        }

        var cosifs = await _productCosifRepository.GetByProductCodeAsync(productCode, cancellationToken);
        return cosifs.Select(ToProductCosifOption).ToArray();
    }

    private static (int? month, int? year) ResolvePeriodFilter(ManualMovementInputModel input)
    {
        return input.Month.HasValue && input.Year.HasValue
            ? (input.Month.Value, input.Year.Value)
            : (null, null);
    }

    private static ProductOption ToProductOption(Product product)
    {
        var displayText = string.IsNullOrWhiteSpace(product.Description)
            ? product.Code
            : product.Description.Trim();

        return new ProductOption
        {
            Code = product.Code,
            DisplayText = displayText
        };
    }

    private static ProductCosifOption ToProductCosifOption(ProductCosif productCosif)
    {
        var classification = productCosif.Classification?.Trim() ?? string.Empty;

        return new ProductCosifOption
        {
            ProductCode = productCosif.ProductCode,
            CosifCode = productCosif.CosifCode,
            Classification = classification,
            DisplayText = $"{productCosif.CosifCode} - ({classification})"
        };
    }
}
