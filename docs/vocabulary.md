---
type: Reference
title: Vocabulary
description: Working terms for the simulation and its initial domain.
tags: [vocabulary, simulation, ecs]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Simulation and ECS

These are working definitions, not a finalized design.

| Term | Meaning |
| --- | --- |
| Simulation | A model that changes over simulated time according to rules. |
| [World](world/world.md) | The container and context for a simulation's state. |
| Domain | The subject being simulated, such as microfinance. |
| ECS | Entity Component System: an approach organizing identity, data, and behavior into entities, components, and systems. |
| [Entity](entities/participants.md) | An identity in the world that can be associated with components; it may represent a participant. |
| Component | A piece of data associated with an entity, such as savings. |
| System | Logic that operates on entities with relevant components. |
| [Rule](rules/monthly-cycle.md) | A description of how simulation state changes; its relationship to ECS systems is still being explored. |
| Simulated time | Time within the model, distinct from real-world playback time. |
| [Population](population/population.md) | The participants in a world. |
| [Metric](metrics/measurements.md) | A measurement derived from simulation state. |
| [Control](controls/controls.md) | An input or command used to explore the simulation. |

# Borrower domain

| Term | Meaning |
| --- | --- |
| [Borrower](domain/borrower.md) | A household represented in the initial financial sandbox. |
| Income | Money received by a household. |
| Expenses | Money spent by a household. |
| Savings | A household's accumulated resources. |
| Debt | A household's outstanding borrowing. |
| [Cash flow](domain/cash-flow.md) | Income minus expenses and debt payment for a month. |
| [Borrower status](domain/borrower-status.md) | A proposed financial condition: healthy, stressed, distressed, or defaulted. |
| [Interest rate](domain/interest-rate.md) | A model input that affects monthly debt payments. |
| [Economic stress](domain/economic-stress.md) | A model input that affects income volatility and expenses. |