---
type: Architecture
title: Simulation hosting and presentation direction
description: Current intent for the simulation core, REST API, and future hosts.
status: draft
tags: [architecture, simulation, presentation]
---

# Simulation hosting and presentation direction

## Context

The project is a simulation, not only a web application. React and TypeScript
are a convenient presentation for exploring it now, while integration with a
game engine may be useful later. No target engine has been selected.

The current web client uses a REST API to read the simulation snapshot, change
controls, and request simulation steps. This API is more than a transport
detail: its contract expresses how a client operates the simulation and what
state it can observe.

## Current direction

Keep the simulation behaviour independent of its presentation and host. The
current web API is an adapter for the React client, not the definition of the
simulation itself. Preserve this separation while continuing to use React and
the REST API; there is no need to introduce a second host or a reusable engine
package before a concrete integration requires one.

If a game-engine integration becomes real, choose its boundary from the
engine's actual needs. It might call the simulation directly or communicate
with a hosted simulation. Do not design an engine-specific interface before
knowing the target and its runtime constraints.

## Live interaction and precomputed runs

The current simulation advances in discrete steps. A user can change controls
between steps, observe the results, and adjust controls in response. This
feedback loop may be central to the domain.

Precomputing a run would let the presentation browse or play back completed
results independently of a running simulation. However, the completed run
would not respond to a mid-run control change. Supporting that would require
creating a new continuation or branch. Persisted histories would also add data
management, reproducibility, and versioning concerns.

For now, retain the live, step-driven interaction and do not add persisted
history or replay machinery. Reconsider this if the domain establishes that
users should primarily explore fixed scenarios rather than intervene in
response to observed outcomes.

This is also an API design decision, not merely a presentation choice. The
current contract operates on a live simulation; precomputed runs would need
the API to represent runs and their histories, as well as define what happens
when a user changes controls.

## Questions to resolve when needed

* Is intervention in response to observed results a defining capability?
* Should a run represent one scenario, a sequence of planned control changes,
  or an interactive trajectory?
* What integration boundary does a selected game engine require?
