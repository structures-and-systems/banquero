---
type: Domain Concept
title: Cash flow and savings
description: How monthly income, expenses, and debt payments affect savings.
tags: [domain, cash-flow, savings]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Starting assumptions

The exploration defines a [borrower's](borrower.md) monthly net cash flow
and savings update as:

```text
cashFlow = income - expenses - debtPayment
savings += cashFlow
```

The [monthly cycle](../rules/monthly-cycle.md) places these relationships
in the sequence of simulation events. [Interest rate](interest-rate.md)
and [economic stress](economic-stress.md) influence the inputs.

# Open questions

* Can savings cover a debt-payment shortfall?
* How are insufficient funds and unpaid debt represented?
