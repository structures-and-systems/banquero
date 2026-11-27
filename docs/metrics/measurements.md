---
type: Simulation Concept
title: Measurements
description: The role and boundaries of simulation metrics.
tags: [simulation, metrics]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Purpose

Metrics describe measurements and related calculations over simulation
state. They help make the evolution of a [world](../world/world.md)
understandable without determining how the world changes.

The exploration proposes [borrower status counts](borrower-status-counts.md),
[average savings](average-savings.md), and [average debt](average-debt.md).
These measurements describe a population at a point in simulated time.

# Boundaries

* [Rules](../rules/monthly-cycle.md) change simulation state; metrics
  derive measurements from it.
* [Visuals](../visuals/presentation.md) present measurements; a metric's
  meaning and calculation do not depend on how it is displayed.
* Borrower statuses, savings, and debt are domain concepts. Counting and
  averaging are more general mathematical ideas, even though these
  particular metrics are specific to the borrower domain.

The project may eventually host different domains. These examples do not
assume that every domain has borrowers, savings, or debt, nor prescribe
how shared metric machinery should be implemented.

# Open questions

* When are metrics calculated: on request, after each step, or both?
* Is measurement history needed, or only the current state?
