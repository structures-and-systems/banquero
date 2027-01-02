---
type: Reference
title: Devlog
description: Author's journal and development log for project updates and progress. Intended for quick nuggets of information and observations. This is a live document arranged chronologically.
tags: [notes, log]
status: live
generated: User
---

# 27 November 2026

- Started the development log for the project.
- Documenting initial thoughts and progress.

## High-Level Starting Components

| Component                  | Responsibility                                                                                                                                             |
| -------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Borrower                   | Holds one household’s state: income, expenses, savings, debt, payment, and status.                                                                         |
| World                      | Holds the population of borrowers and the current point in the simulation. It’s the whole simulated “world,” not necessarily where every rule should live. |
| Simulation rules           | Describe how a borrower’s state changes during a month, including how status is determined. They operate on simulation data, not UI or rendering details.  |
| Simulation controls        | Provide model inputs such as interest rate and economic stress. Simulation speed is different: it controls how often months run, not what a month means.   |
| Population creation        | Creates the starting borrowers and their varied characteristics. It can come later; initial borrowers could be specified manually.                         |
| Metrics and visual mapping | Derive counts, averages, particle positions, and colours from the world. These are views of the state, not the state itself.                               |
| App/UI                     | Handles Run Month, Run Year, Reset, controls, and displaying results. It asks the simulation to advance, then presents the updated world.                  |



# 01 January 2027

- All previous works were scratched and thrown away for a fresh start.
- I took a much more simple approach as a starting point.
- Pivoted around 18 December (14 days ago)
- changes and directions are now based on the [Rules and Assumptions](rules.md)

## Starting Point - Project Foundation

- Starting with a simpler model gave me clearer direction on how I can proceed.
- I now have a simple household model together with simple rules and assumptions.
- I reckon this is a good stage to build upon before making anything more complex.
- At this point, I assume I can start to observe interesting outcomes despite the simplicity of everything.
- I am now documenting.
- Then I will proceed with a presentation layer to have SOME visualisation instead of me keeping on the console.

## Documentation

- Started documenting the new approach and structure.
- Focused on capturing the core components and their responsibilities.

# 02 January 2027

- 