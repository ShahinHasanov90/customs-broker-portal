using BrokerPortal.Core;
using BrokerPortal.Models;
using Microsoft.AspNetCore.Mvc;

namespace BrokerPortal.Controllers;

public class ClientsController : Controller
{
    private readonly IClientRepository _clients;
    private readonly IBrokerRepository _brokers;
    private readonly PowerOfAttorneyService _poa;

    public ClientsController(
        IClientRepository clients,
        IBrokerRepository brokers,
        PowerOfAttorneyService poa)
    {
        _clients = clients;
        _brokers = brokers;
        _poa = poa;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var broker = (await _brokers.ListAsync(ct)).FirstOrDefault();
        if (broker is null)
        {
            return View(new ClientListViewModel());
        }

        var clients = await _clients.ListByBrokerAsync(broker.Id, ct);
        var poaList = await _clients.ListPoaByBrokerAsync(broker.Id, ct);

        var rows = clients.Select(c => new ClientRow(
            c,
            _poa.HasActivePoa(poaList, broker.Id, c.Id))).ToList();

        return View(new ClientListViewModel { BrokerName = broker.Name, Rows = rows });
    }

    public IActionResult Create() => View(new CreateClientViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateClientViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var broker = (await _brokers.ListAsync(ct)).FirstOrDefault();
        if (broker is null)
        {
            ModelState.AddModelError(string.Empty, "No broker is configured.");
            return View(model);
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var client = new ClientImporter
        {
            BrokerId = broker.Id,
            CompanyName = model.CompanyName,
            TaxId = model.TaxId,
            OnboardedOn = today,
            Active = true
        };
        await _clients.AddAsync(client, ct);

        if (model.CreatePoa)
        {
            await _clients.AddPoaAsync(new PowerOfAttorney
            {
                BrokerId = broker.Id,
                ClientImporterId = client.Id,
                ValidFrom = today,
                ValidTo = today.AddYears(1),
                DocumentReference = model.PoaReference ?? $"POA-{DateTime.UtcNow:yyyyMMdd}-{client.Id.ToString()[..6]}",
                Status = PowerOfAttorneyStatus.Active
            }, ct);
        }

        return RedirectToAction(nameof(Index));
    }
}
