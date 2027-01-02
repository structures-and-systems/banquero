# Client layer plan: visualisation and presentation

Scope: planning steps 4 to 6 only. These are the REST adapter, the React client, and the controls, metrics and feedback views. Core simulation logic is out of scope.

Status: draft for review. No code has changed.

## Goal

Give the author a client layer for visual feedback while the simulation is developed. Basis: `author/intent.md`, `author/devlog.md`, `architecture/simulation-hosting-direction.md`, `architecture/philosophy.md`.

## Ground rules

- **The client is a view.** It never computes rules. Metrics are counts and averages over the snapshot, which `devlog.md` allows.
- **Controls apply between steps**, as `simulation-hosting-direction.md` requires.
- **No persisted history on the server.** Session history stays in client memory.
- **The core is read through a narrow port.** Core model changes touch only the mapper in the adapter.
- **Gate:** `philosophy.md` requires explicit approval before touching core code or adding a new component. Items marked **[APPROVE]** need it.

## Phase 0: Agree scope and touch points

1. Confirm scope is steps 4 to 6 only.
2. **[APPROVE]** API location. Option A: a new `Banquero.Api` project that references the core (recommended, so the core has no HTTP dependency). Option B: an API folder inside the existing `Banquero` web project.
3. **[APPROVE]** Allow a read-only snapshot method on `SimpleWorld`. No rule logic changes.
4. **[APPROVE]** Allow the core to accept control values (interest rate, economic stress) between steps. Until the rules use them, they can be stored and ignored.
5. **[APPROVE]** Test tooling. The repo has no test project. Proposed: xUnit for the API, Vitest for the client.
6. Decide whether the client stays web-only for now, with WebView2 deferred. The memory says WebView2 is preferred, but the docs don't mention it.

## Phase 1: API contract

7. Define the contract in a document under `docs/architecture/`: endpoints, request and response shapes, error format.
8. Use camelCase JSON.
9. `SimulationSnapshot`: cycle or month number, controls, households, summary.
10. Household DTO: id, tier, income, expenses, savings, negative cycles, and stress and resilience if present.
11. Keep the DTO separate from the core type, so core renames don't leak to clients.
12. Summary: counts by tier, average savings, average income.
13. `ControlsDto`: interest rate and economic stress, with ranges documented.
14. `StepRequest` with `count` (default 1, documented maximum).
15. `ResetRequest` with an optional seed field, unused until the core is seeded.
16. `ProblemDetails` is the only error shape.
17. Document the errors: out-of-range control, invalid step count, busy.
18. Step responses return the full snapshot, so the client never needs a second request.
19. `GET /api/snapshot` supports page reload.

## Phase 2: Endpoints

20. `GET /api/snapshot` returns the current snapshot.
21. `POST /api/steps` with `{count}` advances the simulation and returns the snapshot.
22. `PUT /api/controls` sets interest rate and stress and returns the snapshot.
23. `POST /api/reset` rebuilds the world and returns the snapshot.
24. Invalid input returns 400 with ProblemDetails.
25. A step already running returns 409.
26. Unexpected errors return 500 with a correlation id, and no stack trace in the body.
27. Request validation is a small pure function that can be unit-tested.

## Phase 3: Host and concurrency

28. Create the API project with Minimal APIs, targeting net10.0 to match the core.
29. Enable nullable reference types and implicit usings, as in the core.
30. Define an `ISimulationSession` port in the API project. The API depends only on this port.
31. Implement the port with a thin adapter that calls the core.
32. Keep one simulation instance per process.
33. Serialise access with a lock or single-slot queue.
34. Reject concurrent steps with 409, not queueing.
35. Read settings from `appsettings.json`, reusing `AppSettings` where it fits.
36. Register services with dependency injection in `Program.cs`.
37. `/health` for a liveness check.
38. Configure JSON serialisation once, in one place.
39. Log each request and step at information level, without household detail.
40. Bind to a fixed local port, documented in one place.

## Phase 4: Fake simulation

41. Write an in-memory fake implementing `ISimulationSession`, with fixed data.
42. Build and test the client against the fake before the core is ready.
43. Make the fake deterministic: same input, same output.
44. The fake changes tier counts in a simple, visible way, so charts have something to show.
45. Keep the fake out of the production path.
46. A setting selects the fake or the real core.

## Phase 5: Client scaffold

47. Create `client/` with Vite, React and TypeScript. The folder already exists with an empty `src/core/main.ts`.
48. Strict TypeScript.
49. ESLint with the default React rules.
50. Vite dev proxy for `/api` to the API port, so no CORS setup is needed.
51. Typed API client in `src/api/`, one function per endpoint.
52. Validate responses at the boundary with a small runtime check, so contract mismatches fail loudly.
53. Keep `src/core/main.ts` as the entry point, or move it to `src/main.tsx` and note that in the README.
54. README in `client/` with run steps.

## Phase 6: State

55. Latest snapshot held in one place: `useReducer` in a context. No state library yet.
56. Pending requests tracked as a status, so buttons disable while a request is in flight.
57. Controls are draft values until a slider is released, then one PUT is sent.
58. Control changes apply only between steps, by being sent before the next step.
59. Session history array in memory: one entry per step with tier counts and summary values.
60. Cap history length at a documented size, or warn when it grows large.
61. Clear history on Reset.
62. History stays out of the server, per the hosting doc.

## Phase 7: Controls panel

63. Run Month sends one step.
64. Run Year sends twelve steps as one request with `count: 12`.
65. Reset, with a confirmation step.
66. Interest-rate slider with the documented range.
67. Economic-stress slider with the documented range.
68. Show current control values beside the sliders.
69. Play and pause repeat Run Month on a timer.
70. Speed options need your input. `devlog.md` says speed controls how often months run, but doesn't list values.
71. Pause the timer on reset or a failed request.
72. Disable play while a request is pending, so requests can't overlap.

## Phase 8: Metrics panel

73. Counts by tier: lower, middle, upper, bankrupt.
74. Average savings and average income, from the snapshot summary.
75. Current cycle or month number.
76. Number of households.
77. Compute nothing the server doesn't return, except simple counts or averages over the household list.
78. One formatting helper, so units and decimals are consistent.
79. Clear empty and loading states before the first snapshot.

## Phase 9: Feedback views

80. Tier-count time series as a simple SVG line chart from session history.
81. Sortable table of households, for inspecting individuals.
82. Household detail view on row click.
83. Toggle to show or hide each tier in the chart.
84. Mark control changes on the chart, so you can see when a setting changed.
85. Ask before adding a charting library. Hand-written SVG is enough for line charts.

## Phase 10: Visual mapping

86. 2D scatter of households, income and savings as axes, coloured by tier.
87. Label the axes with units.
88. Colour scheme readable for colour-blind users, with shape or pattern as well.
89. Choose the axes with you, since `devlog.md` names the views but not the axes.
90. Defer 3D rendering until you ask for it. It isn't in the docs.
91. The mapping is a pure function from snapshot to positions and colours, so it can be tested.

## Phase 11: Quality and accessibility

92. Every control has a visible label and keyboard access.
93. Loading and error states announced through an ARIA live region.
94. Respect reduced-motion preferences for any animation.
95. Test with a few hundred and a few thousand households, to check responsiveness.

## Phase 12: Validation

96. API tests against the fake: success, invalid input, and busy.
97. Client tests: reducer, metrics helper, request validation, mapping function.
98. `dotnet build .\Banquero\Banquero.csproj` and the API build.
99. Client build and lint.
100. Manual check: start both, run a month, run a year, move each slider, reset, confirm views update.

## Risks

- **Core churn.** The snapshot mapper absorbs core changes. Keep it small and tested.
- **Metric meaning.** Averages and tier counts depend on the canonical model. Don't show a number until its definition is settled.
- **Overlapping requests.** The busy lock and disabled buttons both need to work.
- **Scale.** Household count is configurable. Test large counts early.
- **Fake and real drift.** Keep both behind one port, and run the same contract tests against each.

## Done when

- Run Month, Run Year, Reset and both sliders work end to end, on the fake and the real core.
- Tier counts, averages and the history chart update after each step.
- Controls can't change mid-request, and errors show a clear message.
- The client contains no rule logic.
- The API and client both build, and the tests pass.

## Decisions needed

1. Approve items 2 to 5 (API location, snapshot, control hook, test tooling).
2. Speed values for play (item 70).
3. Metrics to add beyond tier counts and averages.
4. Scatter axes: income and savings? (item 86)
5. WebView2: in scope now or later? (item 6)
