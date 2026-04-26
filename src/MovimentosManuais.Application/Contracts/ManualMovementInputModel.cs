using System.ComponentModel.DataAnnotations;

namespace MovimentosManuais.Application.Contracts;

public sealed class ManualMovementInputModel
{
    [Required(ErrorMessage = "Informe o mês do movimento.")]
    [Range(1, 12, ErrorMessage = "O mês deve estar entre 1 e 12.")]
    [Display(Name = "Mês")]
    public int? Month { get; set; }

    [Required(ErrorMessage = "Informe o ano do movimento.")]
    [Range(1, 9999, ErrorMessage = "O ano deve possuir até quatro posições.")]
    [Display(Name = "Ano")]
    public int? Year { get; set; }

    [Required(ErrorMessage = "Selecione um produto.")]
    [Display(Name = "Produto")]
    public string ProductCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione um Cosif.")]
    [Display(Name = "Cosif")]
    public string CosifCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o valor do movimento.")]
    [Display(Name = "Valor")]
    public decimal? Value { get; set; }

    [Required(ErrorMessage = "Informe a descrição do lançamento.")]
    [StringLength(50, ErrorMessage = "A descrição deve possuir no máximo 50 caracteres.")]
    [Display(Name = "Descrição")]
    public string Description { get; set; } = string.Empty;
}
