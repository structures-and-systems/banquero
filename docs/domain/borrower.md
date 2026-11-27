---
type: Domain Concept
title: Borrower
description: A household and its financial circumstances.
tags: [domain, borrower]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Meaning

A borrower represents a household trying to survive in the simulated
world. The exploration describes the following characteristics:

| Characteristic | Meaning in the starting model |
| --- | --- |
| Identity | Distinguishes one borrower from another. |
| Income | Money received by the household. |
| Expenses | Money spent by the household. |
| Savings | The household's accumulated resources. |
| Debt | The household's outstanding borrowing. |
| Monthly payment | The amount associated with paying debt each month. |
| Status | The household's proposed financial condition or default state. |

[Cash flow](cash-flow.md) connects income, expenses, payments, and savings.
[Borrower status](borrower-status.md) describes the proposed conditions.
The [entities](../entities/participants.md) boundary represents a borrower
as a participant in the world.

# Open questions

* How is the monthly payment calculated and how does payment affect debt?
* What decisions, if any, can a borrower make?
