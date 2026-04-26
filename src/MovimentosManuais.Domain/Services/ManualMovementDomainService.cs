using MovimentosManuais.CrossCutting.Entities;
using MovimentosManuais.Domain.Exceptions;

namespace MovimentosManuais.Domain.Services;

public sealed class ManualMovementDomainService : IManualMovementDomainService
{
    public ManualMovement CreateForInsertion(
        int month,
        int year,
        Product? product,
        ProductCosif? productCosif,
        string description,
        decimal? value,
        string userCode,
        DateTime movementDate)
    {
        if (month is < 1 or > 12)
        {
            throw new BusinessRuleException("Informe um mês válido entre 1 e 12.");
        }

        if (year is < 1 or > 9999)
        {
            throw new BusinessRuleException("Informe um ano válido com quatro posições.");
        }

        if (product is null || IsInactive(product.Status))
        {
            throw new BusinessRuleException("Selecione um produto ativo para o lançamento.");
        }

        if (productCosif is null || IsInactive(productCosif.Status))
        {
            throw new BusinessRuleException("Selecione um código Cosif ativo para o produto informado.");
        }

        if (!string.Equals(product.Code, productCosif.ProductCode, StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessRuleException("O código Cosif informado não pertence ao produto selecionado.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new BusinessRuleException("Informe a descrição do lançamento.");
        }

        var normalizedDescription = description.Trim();
        if (normalizedDescription.Length > 50)
        {
            throw new BusinessRuleException("A descrição deve possuir no máximo 50 caracteres.");
        }

        if (value is null)
        {
            throw new BusinessRuleException("Informe o valor do movimento.");
        }

        if (string.IsNullOrWhiteSpace(userCode))
        {
            throw new BusinessRuleException("Não foi possível identificar o usuário responsável pela inclusão.");
        }

        if (movementDate == default)
        {
            throw new BusinessRuleException("A data do movimento é obrigatória.");
        }

        return new ManualMovement
        {
            Month = month,
            Year = year,
            LaunchNumber = 0,
            ProductCode = product.Code,
            CosifCode = productCosif.CosifCode,
            Description = normalizedDescription,
            MovementDate = movementDate,
            UserCode = userCode.Trim(),
            Value = value.Value
        };
    }

    private static bool IsInactive(string? status)
    {
        return string.Equals(status?.Trim(), "I", StringComparison.OrdinalIgnoreCase);
    }
}
