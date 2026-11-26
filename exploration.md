# Adaptive Microfinance Risk Simulation

## Slice 0 - Borrower Sandbox

### Objective

Do not validate a lending model.

Do not validate a finance theory.

Validate whether building and exploring this simulation feels interesting enough to continue.

Success means:

> "I spent longer playing with the simulation than I planned."

---

## Scope

A ridiculously small financial ecosystem.

No lender.

No underwriting.

No fraud.

No credit scoring.

No collections.

No portfolio analytics.

Just households trying to survive.

---

## User Experience

Open application.

See a cloud of borrowers in 3D space.

Press:

- Run Month
- Run Year
- Reset

Adjust:

- Interest Rate
- Economic Stress

Watch the borrower population evolve.

Borrowers should visibly migrate between:

- Healthy
- Stressed
- Distressed
- Defaulted

---

## Technology

Frontend:

- React
- TypeScript
- Vite

Visualisation:

- Three.js

State:

- Simple in-memory simulation
- No backend
- No database

---

## Domain Model

### Borrower

```typescript
interface Borrower {
    id: number;

    income: number;
    expenses: number;
    savings: number;
    debt: number;

    monthlyPayment: number;

    status:
        | "healthy"
        | "stressed"
        | "distressed"
        | "defaulted";
}
```

---

## Simulation Rules

### Monthly Cycle

For each borrower:

```text
Receive income
Pay expenses
Pay debt
Update savings
Check status
```

---

### Net Cash Flow

```text
cashFlow
=
income
- expenses
- debtPayment
```

---

### Savings Update

```text
savings += cashFlow
```

---

### Stress Levels

#### Healthy

```text
savings > 6 months expenses
```

Colour:

```text
Green
```

---

#### Stressed

```text
savings between 1 and 6 months
```

Colour:

```text
Yellow
```

---

#### Distressed

```text
savings < 1 month expenses
```

Colour:

```text
Red
```

---

#### Defaulted

```text
cannot make debt payment
```

Colour:

```text
Black
```

---

## Initial Population

Generate 1000 borrowers.

Randomised distributions:

```text
Income
Expenses
Savings
Debt
```

Create three archetypes:

### Stable

- Higher savings
- Moderate debt
- Stable income

### Stretched

- Low savings
- Higher debt

### Risky

- Very low savings
- High debt

---

## Visualisation

Each borrower becomes a particle.

### Position

```text
X = savings
Y = debt
Z = income
```

---

### Colour

```text
Green   = healthy
Yellow  = stressed
Red     = distressed
Black   = defaulted
```

---

### Animation

Each monthly tick:

- particles move
- colours update
- defaulted borrowers remain visible

The world should feel alive.

---

## Controls

### Interest Rate

Range:

```text
0% - 30%
```

Effect:

```text
monthlyPayment
increases
```

---

### Economic Stress

Range:

```text
0 - 100
```

Effect:

```text
income volatility increases
expenses increase
```

---

### Simulation Speed

```text
Paused
1x
10x
50x
```

---

## Metrics Panel

Display only:

```text
Healthy Borrowers
Stressed Borrowers
Distressed Borrowers
Defaulted Borrowers
```

And:

```text
Average Savings
Average Debt
```

Nothing else.

---

## Weekend Milestone

The project is successful if:

- 1000 borrowers animate in Three.js
- monthly simulation works
- colours update
- sliders change outcomes
- population visibly evolves through time

No additional finance features allowed.

---

## Questions To Answer Afterwards

After building:

1. Was it enjoyable to watch?
2. Did any unexpected behaviour emerge?
3. Did I want to add more rules?
4. Did I spend time exploring outcomes?
5. Am I curious about why some borrowers failed?

If the answer to most of those is "yes", continue.

If not, stop before investing months of effort.

---

## Potential Slice 1

Only after Slice 0 succeeds.

Add:

```text
Hidden Reality
vs
Observed Reality
```

Each borrower gets:

- True Income
- Reported Income

Introduce imperfect information.

This is the first genuinely "lending" feature and creates the foundation for every future risk model.