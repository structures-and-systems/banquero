---
type: Domain Concept
title: Economic stress
description: A model input that affects income volatility and expenses.
tags: [domain, economy, stress]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Starting assumptions

The exploration proposes an economic-stress control ranging from 0 to 100.
Increasing economic stress increases income volatility and expenses for
the simulation. Income and expenses contribute to a borrower's monthly
[cash flow](cash-flow.md).

The [controls](../controls/controls.md) expose the input; the
[monthly cycle](../rules/monthly-cycle.md) uses the relevant model inputs
when advancing the simulation.

# Open questions

* How does the stress value translate into income variation and expenses?
* Does stress affect all borrowers alike or vary between households?
