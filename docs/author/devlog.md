---
type: Reference
title: Devlog
description: Author's journal and development log for project updates and progress. This is a live document arranged chronologically.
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

