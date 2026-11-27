---
type: Domain Concept
title: Borrower status
description: The proposed financial stress levels and default condition.
tags: [domain, borrower, status]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Starting assumptions

The exploration describes a [borrower's](borrower.md) status using savings
relative to monthly expenses, with a separate condition for default:

| Status | Condition in the exploration |
| --- | --- |
| Healthy | Savings exceed six months of expenses. |
| Stressed | Savings are between one and six months of expenses. |
| Distressed | Savings are less than one month of expenses. |
| Defaulted | The borrower cannot make the debt payment. |

The [monthly cycle](../rules/monthly-cycle.md) checks status after updating
savings. [Visuals](../visuals/presentation.md) can present these categories
without defining their financial meaning.

# Open questions

* Are the one- and six-month thresholds inclusive for stressed borrowers?
* How is the inability to pay determined, including the use of savings?
* Does default take precedence over savings-based status, and can it end?
* How are thresholds interpreted when monthly expenses are zero?
