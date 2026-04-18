using BrokerPortal.Core;
using BrokerPortal.Models;
using Microsoft.AspNetCore.Mvc;

namespace BrokerPortal.Controllers;

public class DeclarationsController : Controller
{
    private readonly IDeclarationRepository _declarations;
    private readonly IClientRepository _clients;
    private readonly IBrokerRepository _brokers;
    private readonly DeclarationWorkflow _workflow;
    private readonly PowerOfAttorneyService _poa;

    public DeclarationsController(
        IDeclarationRepository declarations,
        IClientRepository clients,
        IBrokerRepository brokers,
        DeclarationWorkflow workflow,
        PowerOfAttorneyService poa)
    {
        _declarations = declarations;
        _clients = clients;
        _brokers = brokers;
        _workflow = workflow;
        _poa = poa;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var broker = await ResolveActiveBrokerAsync(ct);
        if (broker is null)
        {
            return View(Array.Empty<Declaration>());
        }

        var list = await _declarations.ListByBrokerAsync(broker.Id, ct);
        return View(list);
    }

    public async Task<IActionResult> Details(Guid id, CancellationToken ct)
    {
        var declaration = await _declarations.GetAsync(id, ct);
        if (declaration is null)
        {
            return NotFound();
        }

        return View(declaration);
    }

    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var broker = await ResolveActiveBrokerAsync(ct);
        if (broker is null)
        {
            return RedirectToAction("Index", "Clients");
        }

        var clients = await _clients.ListByBrokerAsync(broker.Id, ct);
        return View(new CreateDeclarationViewModel
        {
            AvailableClients = clients.ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateDeclarationViewModel model, CancellationToken ct)
    {
        var broker = await ResolveActiveBrokerAsync(ct);
        if (broker is null)
        {
            return RedirectToAction("Index", "Clients");
        }

        if (!ModelState.IsValid)
        {
            model.AvailableClients = (await _clients.ListByBrokerAsync(broker.Id, ct)).ToList();
            return View(model);
        }

        var authorizations = await _clients.ListPoaByBrokerAsync(broker.Id, ct);
        if (!_poa.HasActivePoa(authorizations, broker.Id, model.ClientImporterId))
        {
            ModelState.AddModelError(nameof(model.ClientImporterId),
                "No active Power of Attorney on file for this client. Onboard a PoA before lodging.");
            model.AvailableClients = (await _clients.ListByBrokerAsync(broker.Id, ct)).ToList();
            return View(model);
        }

        var declaration = new Declaration
        {
            BrokerId = broker.Id,
            ClientImporterId = model.ClientImporterId,
            ReferenceNumber = model.ReferenceNumber
        };

        declaration.AppendEvent(DeclarationEvent.Create(
            declaration.Id,
            DeclarationEventType.Created,
            broker.Agents.FirstOrDefault()?.FullName ?? "system",
            $"Declaration {model.ReferenceNumber} created as Draft."));

        if (!string.IsNullOrWhiteSpace(model.HsCode))
        {
            declaration.AddLine(
                new DeclarationLine(
                    model.HsCode,
                    model.LineDescription ?? string.Empty,
                    model.Quantity,
                    model.UnitOfMeasure ?? "PCE",
                    model.CustomsValue,
                    model.OriginCountry ?? "AZ"),
                broker.Agents.FirstOrDefault()?.FullName ?? "system");
        }

        await _declarations.AddAsync(declaration, ct);
        return RedirectToAction(nameof(Details), new { id = declaration.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(Guid id, CancellationToken ct)
    {
        var declaration = await _declarations.GetAsync(id, ct);
        if (declaration is null)
        {
            return NotFound();
        }

        var broker = await _brokers.GetAsync(declaration.BrokerId, ct);
        var actor = broker?.Agents.FirstOrDefault()?.FullName ?? "system";

        try
        {
            _workflow.Transition(declaration, DeclarationStatus.Submitted, actor, "Lodged by broker.");
            await _declarations.UpdateAsync(declaration, ct);
        }
        catch (InvalidTransitionException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Withdraw(Guid id, string? reason, CancellationToken ct)
    {
        var declaration = await _declarations.GetAsync(id, ct);
        if (declaration is null)
        {
            return NotFound();
        }

        var broker = await _brokers.GetAsync(declaration.BrokerId, ct);
        var actor = broker?.Agents.FirstOrDefault()?.FullName ?? "system";

        try
        {
            _workflow.Transition(declaration, DeclarationStatus.Withdrawn, actor, reason);
            await _declarations.UpdateAsync(declaration, ct);
        }
        catch (InvalidTransitionException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<Broker?> ResolveActiveBrokerAsync(CancellationToken ct)
    {
        // Real deployment would resolve this from the signed-in user's claims.
        var brokers = await _brokers.ListAsync(ct);
        return brokers.FirstOrDefault();
    }
}
