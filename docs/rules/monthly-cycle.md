---
type: Simulation Concept
title: Monthly cycle
description: How simulated state changes over time.
tags: [simulation, rules, time]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Purpose

Simulation rules describe how the [world](../world/world.md) changes as
simulated time advances. They express model behaviour independently of
the interface that requests a step or displays its result.

# Starting idea

The exploration proposes a monthly cycle for each
[borrower](../domain/borrower.md):

1. Receive income.
2. Pay expenses.
3. Pay debt.
4. Update savings using [net cash flow](../domain/cash-flow.md).
5. Check [borrower status](../domain/borrower-status.md).

[Interest rate](../domain/interest-rate.md) increases monthly payments,
while [economic stress](../domain/economic-stress.md) increases income
volatility and expenses. Running a year would advance twelve monthly
cycles; simulation speed instead controls how frequently cycles are requested.

These are ideas to explore, not complete financial rules. In particular,
the exact calculation of payments, the treatment of insufficient funds,
and what happens after default remain undecided.

# Boundaries

Rules operate on simulation state and relevant model inputs, rather than
rendering particles or handling buttons. [Controls](../controls/controls.md)
provide inputs and commands; [visuals](../visuals/presentation.md) present
the resulting state.

# Open questions

* How are the domain concepts' open questions resolved when applying a cycle?
* How do income and expenses vary from month to month, including under stress?
