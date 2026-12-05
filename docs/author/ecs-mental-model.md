---
title: ECS Mental Model
description: A practical mental model for exploring Entity-Component-System architecture in Banquero.
status: draft
tags: [ECS, architecture, mental model]
---

# ECS Mental Model

This note explains Entity-Component-System (ECS) architecture and how it
could be used to explore Banquero's simulation. It is a guide to thinking
about the design, not a specification of an existing ECS framework or a
decision to build one.

## The idea in brief

An ECS organises a simulation around three concepts:

| Concept | Question | Example |
| --- | --- | --- |
| **Entity** | Which individual are we talking about? | Borrower 42 |
| **Component** | What state or capability is associated with it? | Savings, debt, income |
| **System** | What process acts on entities with the relevant components? | Calculate income, collect repayments |

An entity is commonly an identifier. Components are associated with that
identifier, and systems select entities according to the components they
need. A system then reads or changes those components to carry out a rule.

```text
Entity 42
  Savings:  100
  Debt:     500
  Income:   200
  Expenses: 150

Repayment process:
  Select eligible entities with the required state.
  Read their financial state and the interest rate.
  Apply the repayment and update the affected state.
```

The numbers above are illustrative, not approved lending assumptions. The
entity's identity and its components together represent a borrower; having
those components does not automatically make it a borrower unless the
domain defines that meaning.

## ECS and object-oriented design

A common object-oriented approach places an individual's state and behaviour
together:

```csharp
class Borrower
{
    public decimal Savings;
    public decimal Debt;

    public void RepayLoan()
    {
        // Apply the borrower's repayment rule.
    }
}
```

An ECS approach commonly puts the process in a system that operates on
entities and their components:

```text
RepaymentSystem
  selects eligible entities with the required components
  applies the repayment rule to each selected entity
```

This is a difference in **organisation**, not a test of whether a language or
program is object-oriented. ECS can be implemented with classes and can
coexist with object-oriented domain types. Moving `RepayLoan()` into a class
called `RepaymentSystem` alone does not establish an ECS: the entity,
component association and selection model matter too.

The useful questions are:

1. What identifies an individual?
2. Where does its state live?
3. How does a process find the individuals it applies to?
4. Who is responsible for changing that state?

## Entities

An entity is typically a stable identity within a world:

```csharp
public readonly record struct EntityId(int Value);
```

The identifier distinguishes individuals; it does not, by itself, describe
their financial situation. Components provide state, while the domain
determines what a particular composition means.

For example, the domain might define a borrower using a borrower marker or
another explicit classification alongside financial components. A household
with savings and income is not necessarily a borrower. Whether such a marker
is useful depends on the rules and entities the simulation actually needs.

An entity does not have to be represented by a `Borrower` class. Equally, a
`Borrower` class is not inherently wrong: choose the representation that
makes the domain and its rules understandable.

## Components

Components commonly hold state associated with an entity:

```csharp
public readonly record struct Savings(decimal Amount);
public readonly record struct Debt(decimal Outstanding);
public readonly record struct Income(decimal MonthlyAmount);
public readonly record struct Expenses(decimal MonthlyAmount);
```

These are examples of possible types, not types currently used by Banquero.
In an ECS, the component store would associate each value with an entity.

Components are usually kept focused on their state rather than orchestrating
simulation workflows. Small operations that clarify or protect a value's
validity can still be appropriate; keeping components simple does not require
banning every method.

Not all state belongs in a per-entity component. For example, an interest rate
or economic-stress setting may apply to the simulation as a whole. A system
can receive such settings as explicit inputs rather than duplicating them
across every entity.

### Choosing component size

Group values when they represent a coherent concept and are commonly used
or changed together. Separate them when the distinction helps express real
rules, optional capabilities or access patterns.

For example, a position with `X`, `Y` and `Z` coordinates often makes sense as
one component. Conversely, savings and debt describe different financial
concepts and may be useful separately. Neither single-field components nor
larger components are automatically better.

Avoid merging unrelated state merely to reduce the number of types, but also
avoid splitting every field without a practical reason. Consider the domain
meaning, which processes use the values, and how the chosen ECS implementation
stores and accesses them.

## Systems

A system represents a process or rule applied to the relevant entities.
Examples might include income calculation, expense calculation, repayment
and default assessment.

A system needs an explicit contract:

- **Selection:** which entities and components are required?
- **Inputs:** which component values and world-level settings are read?
- **Outputs:** which values change, and are any events produced?
- **Timing:** when does it run, and which other processes must run first?
- **Exceptions:** what happens to ineligible entities or invalid state?

Systems need not always mutate state: they can also calculate a result,
produce an event or derive a read-only view. A function that changes state is
not automatically an ECS system; the important distinction is how it
participates in the entity-and-component model.

Systems can be ordinary C# classes or functions. Their exact API depends on
the storage and scheduling mechanisms in use; an empty
`Execute(World world)` method does not, by itself, explain those mechanisms.

## Worked example: one repayment step

The following is **conceptual pseudocode**. It illustrates the relationships,
not an API provided by this project or a complete lending model.

Assume the domain marks borrowers explicitly. For this example, a repayment
process needs a borrower's status, savings, income, expenses and debt, plus
the world's interest-rate setting:

```text
for each entity with Borrower, Status, Savings, Income, Expenses and Debt:
    if Status is Defaulted:
        skip this entity

    read Savings, Income, Expenses and Debt
    read the world's InterestRate
    calculate the scheduled payment and available money

    if available money is less than the scheduled payment:
        write the resulting Savings, Debt and Defaulted Status
    otherwise:
        write the resulting Savings, Debt and Status
```

This example shows the essential ECS interaction:

1. The entity identifies the borrower being processed.
2. The required component set selects which entities the process can handle.
3. The process reads several components and a world-level setting.
4. The resulting component values are written back for the same entity.

A real implementation must also decide how entities missing required
components are handled. A query might exclude them, but the application may
need validation to report an incomplete borrower rather than silently skip
one. It must also define how component updates are committed and how failures
are surfaced.

The current prototype's monthly calculation is in
[`World.ApplyMonthlyCycle`](../../Banquero/World.cs). It uses income, expenses,
savings, debt, status and controls, not debt alone. The code defines the
current behaviour; this pseudocode intentionally does not replace or
validate its financial assumptions. See the [README](../../README.md) for a
summary of the implemented rules.

### Order matters

The repayment calculation depends on current income and expenses, and status
depends on the result of the cycle. If these operations become separate
systems, their order and the values each reads must be explicit.

Splitting the existing per-borrower cycle into passes over the whole population
can also change behaviour. For example, the current calculation uses a shared
random generator: changing the order in which random values are drawn can
change results even with the same seed. Preserve the existing order and random
draws when behaviour must remain unchanged, or document and test any
intentional difference.

## Events

An event can describe something that happened, such as a borrower defaulting:

```csharp
public sealed record LoanDefaultedEvent(EntityId BorrowerId);
```

Events are optional; an ECS does not require an event bus or event sourcing.
If events become useful, decide when they are produced, who consumes them and
how long they are kept. A record is a convenient way to represent a fact, but
its immutability also depends on the members it contains.

## Framework and domain boundaries

If a reusable simulation mechanism proves useful, it should not need to know
the details of a particular lending rule. Conversely, the domain should
express what income, debt, repayment and default mean without depending on a
UI or a report.

Possible categories are:

| General simulation mechanism | Domain-specific meaning |
| --- | --- |
| Entity identity and component storage | Borrowers, savings and debt |
| Selecting entities for a process | Which borrowers are eligible for repayment |
| Scheduling simulation steps | The order and meaning of lending rules |
| A mechanism for communicating events, if needed | What a default event means |

This table is a way to reason about responsibilities, not a proposed package
structure. Some concepts may not need an abstraction at all. An actual
boundary should follow demonstrated reuse and keep dependencies clear.

## Banquero today

The prototype is a borrower simulation exploring a potentially reusable
simulation container. It is not currently a general-purpose ECS:

- [`Borrower`](../../Banquero/Models/Borrower.cs) holds the mutable household
  state.
- [`ComponentStore`](../../Banquero/Components/Components.cs) associates
  borrower IDs with borrower objects; it is not a generic component store.
- [`World`](../../Banquero/World.cs) holds time and controls and applies the
  monthly borrower rules.
- [`SimulationService`](../../Banquero/Simulation/SimulationService.cs)
  coordinates access to the world and creates snapshots for clients.

These responsibilities provide useful starting points for exploration, but
their names do not imply that separate ECS components, systems, events or a
reusable framework already exist.

The [author's intent](intent.md) is to explore microfinance while keeping a
possible pivot to another domain in mind. The current
[hosting direction](../architecture/simulation-hosting-direction.md) keeps
simulation behaviour independent of presentation without introducing a
reusable engine package before a concrete need emerges.

## A practical way to explore ECS here

1. **Start with a concrete need.** Identify a rule or variation that is hard
   to express or test in the current model. Do not introduce ECS machinery
   simply because the terminology fits.
2. **Describe the existing behaviour.** Record inputs, outputs, rule order,
   random-number use and representative results. Include edge cases such as
   defaulted borrowers and insufficient funds.
3. **Choose the smallest experiment.** Model the relevant entity state and
   one process, including how entities are selected and updates are applied.
   Compare it with the simpler option of keeping the current model.
4. **Validate the result.** Use characterisation examples to check whether
   the experiment preserves the current behaviour. Treat intended changes
   separately and document their rationale.
5. **Extract only what proves reusable.** If another real use demonstrates
   a shared mechanism, consider a boundary then. Do not freeze or package a
   framework that does not yet exist.

The aim is to learn whether ECS helps this simulation and whether a reusable
container is warranted. Microfinance provides concrete rules and constraints
for that exploration; it does not need to prove a general framework in
advance.
