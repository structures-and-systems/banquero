---
type: Author Notes
title: Rules and Assumptions
description: Rules and assumptions for the Banquero world simulation.
status: live
---

# Rules and Assumptions

## Household System

* Tier houselhold system: lower, middle, upper and bankrupt.
* Each household has income and expenses.
* When income exceeds expenses + debt, the difference is counted as savings.

* When income + savings is less than expenses, the difference is counted as debt.

* Debt is counted as negative savings.

* When the "abs(debt)" exceeds household income by a factor (`IncomeFactor`), the household moves a tier lower after (`TierCycle`) cycles. I track this using `NegativeCycles` - every cycle that the household has negative savings.

* When households sustain savings of `IncomeFactor` times their expenses, they move up a tier after the same `TierCycle` cycles.

* Income increases are determined by a random value within the `IncomeIncreaseRange`.
* Lifestyle inflation is set at a fixed rate and affects household expenses over time.

---

* Stress value can go up and down as determined by savings and debt.

* Savings reduces stress while debt increases it. (I'll introduce exponential relationship here)

* Stress resilience is random and constant, ranging from 0 to 1.

* For each cycle with debt, stress value increases - in proportion to resilience.

* Unpaid debt increases stress value for each cycle it is unpaid - in proportion to the total debt amount.

> I don't see the purpose of stress yet. Perhaps when we try to simulate the decision and options to borrow



* Initial savings tied to Tier.