---
type: Simulation Concept
title: Presentation
description: Presenting simulation state and derived metrics.
tags: [simulation, visuals, metrics]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Purpose

Presentation makes the [world](../world/world.md) understandable and
interesting to explore. It reads simulation state and translates it into
visuals and summary metrics; it does not determine financial outcomes.

# Starting idea

The exploration proposes a 3D particle for each
[borrower](../domain/borrower.md), with savings, debt, and income mapped
to X, Y, and Z respectively. It maps [status](../domain/borrower-status.md)
to colour: healthy is green, stressed yellow, distressed red, and
defaulted black. Particles move and change colour as months pass, while
defaulted borrowers remain visible.

The proposed metrics are counts by status, average savings, and average
debt. These are derived views of the population rather than additional
participants or financial rules.

# Boundaries

The application requests state changes via [controls](../controls/controls.md)
and then presents the result. Visual mapping and metrics consume the
model's state; the model does not depend on a rendering library or a
particular user interface.

# Open questions

* How should values map to positions so the population is easy to read?
* How should status colours remain distinguishable and accessible?
* How should animation communicate the passage of simulated time?
