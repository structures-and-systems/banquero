# Banquero

Banquero is an experimental simulation container. The first prototype is a
small borrower sandbox: a population of households changes over simulated
months, while the user adjusts interest rates and economic stress.

This is a toy exploration, not a financial model or lending recommendation.
The [exploration](exploration.md) describes the prototype goal. The
[concept notes](docs/index.md) record the intended boundaries and open
questions; this README explains how the current prototype is put together.

## Run locally

Requires the .NET 10 SDK, Node.js, npm, and curl.

On Linux, start both the simulation API and React client with:

```bash
./run-dev.sh
```

Open `http://localhost:5173/`. The script restores client dependencies when
needed, waits for the API, and stops both servers when you press Ctrl+C.

To start the services manually (including on Windows):

1. In one terminal, start the simulation API:

   ```powershell
   dotnet run --project .\Banquero\Banquero.csproj --urls http://localhost:5000
   ```

2. In another terminal, start the React client:

   ```powershell
   cd .\client
   npm ci
   npm run dev
   ```

3. Open the local URL printed by Vite.

To serve the built client from the .NET app instead, run `npm run build` in
`client`, then start the .NET app and open `http://localhost:5000`.

## System overview

The prototype has an in-memory simulation core, a small HTTP API, and a
React/Three.js presentation. The API owns the simulation state and rules; the
client sends commands and renders returned snapshots.

[![Banquero prototype runtime architecture](docs/diagrams/prototype-runtime.svg)](docs/diagrams/prototype-runtime.svg)

### Runtime flow

1. `Program.cs` registers one in-memory `SimulationService` and exposes the
   API routes listed below.
2. `SimulationService` creates the initial world with
   `BorrowerPopulation.CreateDefault()`.
3. A UI command asks the service to update controls, advance one or twelve
   months, or reset the world.
4. `World` applies one monthly cycle to each borrower that has not defaulted.
5. The service builds a `SimulationSnapshot` containing the month, current
   controls, all borrower snapshots, and aggregate metrics. The React client
   uses it to update the 3D points and metrics panel.

The API and client run as separate development processes. Vite proxies `/api`
requests to the .NET API. For a production build, Vite writes the client into
`Banquero/wwwroot`, which the .NET app serves. The current client is opened in
a browser; a WebView2 host is a preferred future direction, not part of this
prototype.

### Code map

| Area | Source | Responsibility |
| --- | --- | --- |
| HTTP composition | [`Banquero/Program.cs`](Banquero/Program.cs) | Registers the service, configures JSON, serves the UI, and maps routes. |
| Simulation orchestration | [`Banquero/Simulation/SimulationService.cs`](Banquero/Simulation/SimulationService.cs) | Owns the current world, serialises access, applies commands, and derives snapshots and metrics. |
| World and rules | [`Banquero/World.cs`](Banquero/World.cs) | Holds simulated time and controls; advances borrowers through a month and assigns status. |
| Household model | [`Banquero/Models/Borrower.cs`](Banquero/Models/Borrower.cs) and [`BorrowerStatus.cs`](Banquero/Models/BorrowerStatus.cs) | Stores household financial state and its current status. |
| Controls | [`Banquero/Models/SimulationControls.cs`](Banquero/Models/SimulationControls.cs) | Defines the interest-rate and economic-stress inputs and their allowed ranges. |
| State storage | [`Banquero/Components/Components.cs`](Banquero/Components/Components.cs) | Associates borrower IDs with borrower objects. This is a small borrower store, not yet a general-purpose ECS. |
| Initial conditions | [`Banquero/Simulation/BorrowerPopulation.cs`](Banquero/Simulation/BorrowerPopulation.cs) | Creates the deterministic 1,000-household starting population. |
| API response | [`Banquero/Simulation/SimulationSnapshot.cs`](Banquero/Simulation/SimulationSnapshot.cs) | Defines the snapshot, borrower projection, and aggregate metrics returned to the client. |
| Client | [`client/src/App.tsx`](client/src/App.tsx), [`BorrowerCloud.tsx`](client/src/BorrowerCloud.tsx), and [`api.ts`](client/src/api.ts) | Presents controls, the Three.js population view, metrics, and API calls. |

### Model and state

`Borrower` is the mutable household state. It contains baseline income and
expenses, income volatility, current income and expenses, savings, debt,
monthly payment, and `BorrowerStatus`. A borrower's current income and
expenses are recalculated each month from the baseline values and the
economic-stress input.

`World` owns the current simulated month, controls, random generator, and
access to the borrower collection. `ComponentStore` currently stores
`Dictionary<int, Borrower>`; despite the project exploration of ECS concepts,
the prototype does not yet have generic components or systems.

`SimulationSnapshot` is a read projection: clients receive borrower values,
not the mutable `Borrower` instances. Metrics count every borrower by status
and calculate average savings and debt across the whole population, including
defaulted households.

### Implemented monthly rules

These are the prototype's current code behaviours, not validated financial
assumptions:

* The initial population has 1,000 households: IDs 1–400 are stable, 401–750
  stretched, and 751–1,000 risky. A fixed seed makes the initial population
  reproducible.
* Interest rate is treated as an annual percentage. Monthly interest is
  `debt × (interest rate / 100 / 12)`. The scheduled payment is this interest
  plus 2% of current debt; the 2% portion reduces principal.
* Economic stress ranges from 0 to 100. It increases expense levels and the
  range of random monthly income and expense variation. Variation is sampled
  independently for each borrower and month.
* Available money after expenses is `savings + income - expenses`. If it is
  less than the scheduled payment, the borrower defaults, savings are floored
  at zero, and unpaid interest is added to debt. Defaulted borrowers remain
  in the population but are not advanced in later months.
* Otherwise, the payment is deducted from available money, debt is updated,
  and status is recalculated from savings relative to current monthly
  expenses: above six months is healthy, below one month is distressed, and
  the remaining range is stressed. Zero or negative expenses are treated as
  healthy.
* Reset recreates the same seeded population and restores the default controls
  (8% interest, 10 economic stress). Running a year advances twelve monthly
  cycles.

The API rejects controls outside the interest range 0–30 and stress range
0–100. These inputs affect future cycles; changing them does not recalculate
the current month.

### API routes

| Method and route | Effect |
| --- | --- |
| `GET /api/simulation` | Return the current snapshot. |
| `PUT /api/simulation/controls` | Set interest rate and economic stress. |
| `POST /api/simulation/month` | Advance one month. |
| `POST /api/simulation/year` | Advance twelve months. |
| `POST /api/simulation/reset` | Restore the initial world and default controls. |

### Documentation status

The notes under [`docs/`](docs/index.md) describe concepts and proposed
boundaries; they are not all implemented specifications. In particular,
[`docs/rules/monthly-cycle.md`](docs/rules/monthly-cycle.md) describes the
intended monthly sequence but leaves payment calculation, shortfalls, and
post-default behaviour open. This prototype resolves those questions with
the explicit rules above so it can be explored. The code is the source of
truth for what currently runs.

Other useful starting points:

* [Borrower and status concepts](docs/domain/borrower.md)
* [Cash flow concept](docs/domain/cash-flow.md)
* [Interest rate](docs/domain/interest-rate.md) and
  [economic stress](docs/domain/economic-stress.md)
* [Population concept](docs/population/population.md)
* [Metrics concepts](docs/metrics/index.md)
* [Visual presentation concept](docs/visuals/presentation.md)
