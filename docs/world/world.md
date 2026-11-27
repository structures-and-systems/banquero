---
type: Simulation Concept
title: Simulation world
description: The simulation's shared state and context.
tags: [simulation, world]
status: draft
generated: { by: "github-copilot/gpt-6.1-terra" }
---

# Purpose

The world represents the state of a simulation at a point in simulated
time. It contains a population of [participants](../entities/participants.md)
and gives the simulation a shared context in which to evolve them.

# Responsibilities and boundaries

* Keep track of the population and the current point in simulated time.
* Provide the context in which [rules](../rules/monthly-cycle.md) advance
  the simulation; this does not require every rule to live inside `World`.
* Allow the application to inspect the resulting state for
  [measurements](../metrics/measurements.md) and
  [presentation](../visuals/presentation.md).

The application initiates steps and resets in response to
[controls](../controls/controls.md). Creating the initial population is
a separate concern described in [population](../population/population.md).
The world is independent of a particular interface or rendering technology.

# Open questions

* What shared conditions, beyond the population and simulated time, belong
  in the world?
* How should a reset obtain a fresh starting state?
* Which responsibilities should the `World` class itself implement?
