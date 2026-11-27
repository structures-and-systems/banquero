---
type: Metric
title: Average savings
description: Mean savings across a borrower population.
tags: [metrics, borrower, savings]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Meaning

Average savings summarizes the [savings](../domain/borrower.md) of
borrowers in a measured population at a point in simulated time.

# Calculation

For a non-empty measured population, the arithmetic mean is:

```text
average savings = sum of borrower savings / number of borrowers
```

The exploration calls for this average but does not specify which
borrowers to include. For example, whether defaulted borrowers remain
in the calculation is an open question.

# Open questions

* Which borrowers are included in the measured population?
* How should the result be represented when the population is empty?
