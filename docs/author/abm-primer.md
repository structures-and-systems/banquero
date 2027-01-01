---
type: User Study Guide
title: ECS Agent-Based Modelling Primer
description: A primer on agent-based modelling using ECS principles
tag: [abm, ecs, simulation, primer]
status: live
---

# ECS Agent-Based Modelling Primer

## Why Am I Building This?

The goal is not to build an economic model.

The goal is to build a reusable simulation framework capable of representing systems composed of autonomous actors interacting through local rules.

Economics is simply the first domain.

Long term, the same framework should support:

- lending and borrowing
- firms and markets
- supply chains
- organisational systems
- engineering workflows
- AI agent ecosystems

The framework comes first.
The domain is an application of the framework.

---

## Core Principle

Do not model the system.

Model the participants.

The system emerges from participant behaviour.

Instead of:

```text
Economy
    ↓
Behaviour
```

Think:

```text
Agents
    ↓
Decisions
    ↓
Interactions
    ↓
Emergent Economy
```

---

## ECS Mapping

Agent-based modelling maps naturally to ECS.

| ABM Concept | ECS Concept |
|------------|-------------|
| Agent | Entity |
| State | Components |
| Decision | Systems |
| Interaction | Events / Commands |
| World | Shared Resources |
| Simulation Step | Tick |

A useful heuristic:

```text
Components contain facts.

Systems contain decisions.
```

Not:

```text
Components contain behaviour.
```

---

## Fundamental Simulation Loop

Every simulation follows:

```text
Observe
→ Decide
→ Act
→ Update
```

Or:

```text
Current State
→ Decisions
→ Actions
→ New State
```

Over time:

```text
Repeated Local Decisions
→ Global Behaviour
```

This is the foundation of agent-based modelling.

---

## First Domain: Borrowing and Lending

Keep the domain intentionally small.

The objective is not realism.

The objective is learning emergence.

---

## Agents

Initial simulation contains only:

```text
Households
Banks
```

Nothing else.

No government.

No central bank.

No firms.

No stock market.

---

## Household State

```csharp
struct Household
{
    float Cash;
    float Income;
    float Debt;

    bool Defaulted;
}
```

Represents the household's financial state.

---

## Bank State

```csharp
struct Bank
{
    float Capital;
    float Liquidity;

    float RiskTolerance;
}
```

Represents lending capacity.

---

## Economic Environment

Global variables belong to the environment.

```csharp
struct Economy
{
    float InterestRate;
    float Stress;
}
```

These are not owned by any agent.

Agents react to them.

---

## Decisions Drive Behaviour

Agents exist because they make decisions.

A useful design exercise:

```text
What does this agent want?
```

---

### Household Goals

```text
Stay solvent
Maintain cash
Avoid default
```

Possible decisions:

```text
Borrow
Repay
Do nothing
Default
```

---

### Bank Goals

```text
Earn interest
Avoid losses
Preserve capital
```

Possible decisions:

```text
Approve loan
Reject loan
Adjust lending criteria
```

---

## Systems

Each decision becomes a system.

Example:

```text
BorrowingSystem
RepaymentSystem
InterestSystem
DefaultSystem
LoanApprovalSystem
```

Avoid building generic systems.

Build decision systems.

---

## Emergence

Interesting behaviour appears when independent agents interact.

Example:

```text
Interest Rate ↑
    ↓
Debt Cost ↑
    ↓
Defaults ↑
    ↓
Bank Losses ↑
    ↓
Loan Approvals ↓
    ↓
Economic Stress ↑
```

No single agent contains this logic.

The behaviour emerges from interaction.

---

## Three Ingredients of Interesting Simulations

### 1. Heterogeneity

Agents should not be identical.

Instead:

```text
Income:
50,000 - 120,000

Savings:
0 - 20,000

Risk Appetite:
0 - 1
```

Variation creates complexity.

---

### 2. Feedback Loops

Positive feedback:

```text
Stress ↑
→ Defaults ↑
→ Lending ↓
→ Stress ↑
```

Negative feedback:

```text
Interest Rate ↑
→ Borrowing ↓
→ Debt Growth ↓
```

Most dynamics come from feedback.

---

### 3. Delays

Avoid instant reactions.

Example:

```text
Loan approved today

Repayments start
3 months later
```

Delays create cycles and instability.

---

## Practical Build Order

### Version 1

Build:

```text
100 households
1 bank

Borrow
Repay
Default

Interest Rate
Stress
```

Track:

```text
Average Debt
Active Loans
Defaults
Bank Capital
```

---

### Version 2

Add:

```text
Variable Income
```

Income depends on stress.

---

### Version 3

Add:

```text
Bank Failure
```

Banks can become insolvent.

---

### Version 4

Add:

```text
Multiple Banks
```

Introduce competition.

---

## Modelling Heuristics

When adding something new:

Ask:

```text
What resource does it control?
What information does it know?
What decision can it make?
```

If those questions cannot be answered clearly,
the component probably should not exist.

---

## Common Beginner Mistakes

### Mistake 1

Trying to model reality.

Reality is too large.

Model mechanisms instead.

---

### Mistake 2

Adding too many agents.

Start with:

```text
Households
Banks
```

Only.

---

### Mistake 3

Building sophisticated equations.

Simple decision rules usually produce more insight.

---

### Mistake 4

Reading too much theory before building.

Simulation understanding comes from observation.

Build first.

Study second.

Refine third.

---

## The Most Important Principle

Macro behaviour is an outcome.

It is not an input.

```text
Micro Decisions
+
Interactions
+
Time
=
Macro Behaviour
```

If the simulation produces surprising behaviour from simple rules, the model is probably becoming interesting.

That is the objective.