---
type: Simulation Concept
title: Participants
description: Entities that take part in the simulated world.
tags: [simulation, entities]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Purpose

Entities are the participants in the simulated [world](../world/world.md):
agents, players, or other actors whose circumstances and actions the model
represents. For the initial borrower sandbox, a borrower represents a
household trying to survive. Calling it an agent does not imply it must
already make autonomous decisions.

# State

The [borrower domain concept](../domain/borrower.md) describes the
financial characteristics of this participant and links to the proposed
[statuses](../domain/borrower-status.md). These are starting ideas, not a
final schema or a claim that the model is implemented.

# Boundaries

An entity represents a participant and its state. The [rules](../rules/monthly-cycle.md)
describe how that state changes, while the world provides the shared
simulation context. Presentation, such as particle colours, belongs to
[visuals](../visuals/presentation.md), not to the participant.

# Open questions

* What decisions, if any, can a borrower make?
* Which properties are persistent state, and which are derived?
* How should a borrower behave after default?
