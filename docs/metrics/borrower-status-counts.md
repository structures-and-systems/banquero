---
type: Metric
title: Borrower status counts
description: Counts of borrowers in each status.
tags: [metrics, borrower, status]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Meaning

The exploration proposes one count for each
[borrower status](../domain/borrower-status.md): healthy, stressed,
distressed, and defaulted. Each count describes how many
[borrowers](../domain/borrower.md) have that status at a point in
simulated time.

# Calculation

For each status, count the borrowers in the measured population whose
current status matches it. This measurement reads status; it does not
decide the thresholds or the conditions for default.

# Open questions

* Which borrowers are included in the measured population?
* How are borrowers with an undefined status represented in the counts?
