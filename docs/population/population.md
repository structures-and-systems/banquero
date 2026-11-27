---
type: Simulation Concept
title: Initial population
description: Creating an initial set of participants.
tags: [simulation, population]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Purpose

Population creation supplies the initial [participants](../entities/participants.md)
for a [world](../world/world.md). It is distinct from the rules that
change those participants after the simulation begins.

# Starting idea

The exploration suggests 1,000 [borrowers](../domain/borrower.md) with
varied income, expenses, savings, and debt, grouped into archetypes:

| Archetype | Suggested characteristics |
| --- | --- |
| Stable | Higher savings, moderate debt, and stable income. |
| Stretched | Low savings and higher debt. |
| Risky | Very low savings and high debt. |

These are ideas for an interesting starting population, not established
distributions or claims about real households.

For early exploration, a small hand-defined population could help make
individual outcomes understandable before introducing random generation.

# Boundaries

Population creation constructs starting state; the world holds that state,
and the [monthly rules](../rules/monthly-cycle.md) evolve it.
[Reset](../controls/controls.md) needs a starting population, but whether
it recreates the same one or generates another is not yet decided.

# Open questions

* What ranges and distributions are useful for exploration?
* Should runs be reproducible, and should reset reuse the same population?
