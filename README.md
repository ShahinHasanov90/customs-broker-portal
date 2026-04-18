# customs-broker-portal

A web portal for licensed customs brokers who lodge import declarations on behalf of their client importers. The portal models the day-to-day reality of a broker shop: many clients, many declarations, strict lifecycle rules, and a legal requirement that a broker hold an active authorization document before acting for a client.

## Domain

A customs broker is a licensed intermediary between an importer and the customs authority. A single broker firm employs several authorized agents and manages a book of client importers. For each broker-client relationship the broker must hold a valid Power of Attorney (PoA) before lodging declarations on that client's behalf.

Each declaration goes through a regulated lifecycle:

```
Draft -> Submitted -> Accepted -> UnderReview -> Released
                                               -> Rejected
                                 -> Amended (re-enters the flow)
Draft -> Withdrawn
Submitted -> Withdrawn
```

Transitions that are not on this graph are rejected by the workflow service and never persisted. Every transition appends an immutable `DeclarationEvent` so the timeline is auditable after the fact.

## Project layout

```
BrokerPortal.sln
src/
  BrokerPortal.Core/        Domain model, workflow, repository interfaces
  BrokerPortal/             ASP.NET Core 8 MVC web app
    Controllers/            Declarations, Clients
    Views/                  Razor views
    Infrastructure/         In-memory repository implementations
tests/
  BrokerPortal.Tests/       xUnit tests for the workflow and PoA service
```

`BrokerPortal.Core` has no dependency on ASP.NET so it can be exercised directly from tests and, later, reused by a REST API or a worker that consumes messages from the customs authority.

## Build and run

Prerequisites: .NET 8 SDK.

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/BrokerPortal
```

The web app starts on the default Kestrel port (typically `http://localhost:5000`). The in-memory repositories are seeded with one broker, one authorized agent, one client importer, and one active PoA so the UI is usable out of the box.

## Endpoints (MVC)

| Route                                  | Purpose                                              |
| -------------------------------------- | ---------------------------------------------------- |
| `GET  /Declarations`                   | List declarations for the signed-in broker           |
| `GET  /Declarations/Details/{id}`      | Declaration detail with line items and event timeline |
| `GET  /Declarations/Create`            | New declaration form                                 |
| `POST /Declarations/Create`            | Persist a Draft, check PoA, refuse if unauthorized   |
| `POST /Declarations/Submit/{id}`       | Move Draft -> Submitted via workflow service         |
| `POST /Declarations/Withdraw/{id}`     | Withdraw a Draft or Submitted declaration            |
| `GET  /Clients`                        | List client importers and PoA status                 |
| `GET  /Clients/Create`                 | Onboard a new client                                 |
| `POST /Clients/Create`                 | Persist the client and an initial PoA                |

Validation errors (missing fields, illegal transitions, expired PoA) surface as `ModelState` errors and re-render the originating view.

## Design notes

- The workflow graph lives in `DeclarationWorkflow`, not on the entity. Keeping transitions in one place makes them easy to audit and swap for a rule engine later.
- `Declaration` is a class, not a record, because it mutates as events are appended. Value-like pieces (`DeclarationLine`, `DeclarationEvent`) are records.
- `PowerOfAttorneyService.EnsureCanLodge` throws `MissingAuthorizationException` when the broker has no in-date PoA for the client. The controller maps this to a friendly model state error instead of a 500.
- Repositories are behind small interfaces so the in-memory implementations can be replaced with an EF Core implementation without touching the controllers or the domain.
- All in-memory stores use `ConcurrentDictionary` so concurrent requests do not corrupt state during a demo.
- There is no authentication layer in this slice. In production the signed-in user would be resolved to an `Agent` and the controllers would scope everything to that agent's `BrokerId`.

## Testing

`BrokerPortal.Tests` exercises the two pieces of logic that matter most for correctness:

- `DeclarationWorkflowTests` cover legal transitions (Draft to Submitted, Submitted to Accepted, Accepted to Released, etc.) and illegal ones (Released to Draft, Withdrawn to anything), and confirm that successful transitions append an event.
- `PowerOfAttorneyServiceTests` cover the active, expired, and wrong-client cases so a broker cannot lodge without a valid authorization.

Run them with `dotnet test`.

## Extending

Likely next steps:

- Persist to PostgreSQL via EF Core (swap the `InMemory*` repositories).
- Add an `Agent` identity layer backed by OpenID Connect.
- Expose the same domain via a REST API for integration with accounting software.
- Publish `DeclarationEvent`s to a message bus so downstream systems (billing, dashboards) can subscribe.
