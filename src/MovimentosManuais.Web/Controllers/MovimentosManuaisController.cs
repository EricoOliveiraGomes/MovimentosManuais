using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MovimentosManuais.Application.Contracts;
using MovimentosManuais.Domain.Exceptions;
using MovimentosManuais.Web.Configuration;
using MovimentosManuais.Web.Models;

namespace MovimentosManuais.Web.Controllers;

public sealed class MovimentosManuaisController(
    IManualMovementAppService manualMovementAppService,
    IOptions<ManualMovementUiOptions> uiOptions) : Controller
{
    private readonly IManualMovementAppService _manualMovementAppService = manualMovementAppService;
    private readonly ManualMovementUiOptions _uiOptions = uiOptions.Value;

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] int? month, [FromQuery] int? year, CancellationToken cancellationToken)
    {
        var input = month.HasValue && year.HasValue
            ? new ManualMovementInputModel
            {
                Month = month,
                Year = year
            }
            : null;

        var viewModel = await _manualMovementAppService.LoadPageAsync(input, false, cancellationToken);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Include(ManualMovementInputModel input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var invalidViewModel = await _manualMovementAppService.LoadPageAsync(input, true, cancellationToken);
            return View("Index", invalidViewModel);
        }

        try
        {
            var launchNumber = await _manualMovementAppService.IncludeAsync(
                input,
                _uiOptions.DefaultUserCode,
                cancellationToken);

            TempData["SuccessMessage"] = $"Movimento incluído com sucesso. Lançamento gerado: {launchNumber}.";

            return RedirectToAction(nameof(Index), new
            {
                month = input.Month,
                year = input.Year
            });
        }
        catch (BusinessRuleException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            var invalidViewModel = await _manualMovementAppService.LoadPageAsync(input, true, cancellationToken);
            return View("Index", invalidViewModel);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Cosifs([FromQuery] string productCode, CancellationToken cancellationToken)
    {
        var cosifs = await _manualMovementAppService.GetCosifsByProductAsync(productCode, cancellationToken);
        return Json(cosifs);
    }

    [HttpGet]
    public IActionResult Error()
    {
        return View(
            "~/Views/Shared/Error.cshtml",
            new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
    }
}
