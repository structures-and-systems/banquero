---
type: Metric
title: Average debt
description: Mean debt across a borrower population.
tags: [metrics, borrower, debt]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Meaning

Average debt summarizes the [debt](../domain/borrower.md) of borrowers in
a measured population at a point in simulated time.

# Calculation

For a non-empty measured population, the arithmetic mean is:

```text
average debt = sum of borrower debt / number of borrowers
```

The exploration calls for this average but does not specify which
borrowers to include. For example, whether defaulted borrowers remain
in the calculation is an open question.

# Open questions

* Which borrowers are included in the measured population?
* How should the result be represented when the population is empty?
