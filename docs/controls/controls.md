---
type: Simulation Concept
title: Simulation controls
description: Inputs and commands for exploring a simulation.
tags: [simulation, controls]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Purpose

Controls let a user explore the simulation by supplying model inputs and
requesting actions. The exploration suggests these starting points:

| Kind | Examples | Role |
| --- | --- | --- |
| Model inputs | [Interest rate](../domain/interest-rate.md), [economic stress](../domain/economic-stress.md) | Influence the [rules](../rules/monthly-cycle.md) applied to the simulation. |
| Commands | Run Month, Run Year, Reset | Ask the application to advance or restart the [world](../world/world.md). |
| Playback | Paused, 1x, 10x, 50x | Control how frequently the application requests simulation steps. |

# Boundaries

The interface collects user input; application or runtime orchestration
translates commands and playback into simulation operations. The model
defines the meaning of its inputs and steps. Playback speed is not itself
a financial condition and should not change what one simulated month means.

# Current implementation

The React client uses the REST API to read the current snapshot, update
controls, and request simulation steps. A control change can affect the next
step of an ongoing run. See [Simulation hosting and presentation
direction](../architecture/simulation-hosting-direction.md) for the rationale
and trade-offs around this interaction model.

# Open questions

* What do the numerical playback speeds mean in real time?
* Is changing controls in response to observed results during a run a core
  capability, or is a run better understood as a fixed scenario?
* Does reset retain the chosen inputs or restore their initial values?
