---
type: Domain Concept
title: Interest rate
description: A model input that affects monthly debt payments.
tags: [domain, interest, debt]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Starting assumptions

The exploration proposes an interest-rate control ranging from 0% to 30%.
Increasing the interest rate increases a [borrower's](borrower.md) monthly
payment. The payment contributes to monthly [cash flow](cash-flow.md).

The [controls](../controls/controls.md) expose the input; the
[monthly cycle](../rules/monthly-cycle.md) uses the relevant model inputs
when advancing the simulation.

# Open questions

* What period does the quoted rate cover?
* How does the rate translate into a monthly payment?
* How does the rate affect outstanding debt?
