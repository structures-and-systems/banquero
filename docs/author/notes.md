---
type: Reference
title: Project Notes
description: Author's attempt to organise notes and thoughts on the project, including lessons learned and ideas for exploration. Arranged chronologically.
tags: [notes, scratch, learning, ideas]
status: live
generated: User
---

# Project Notes

This is the place where I try to organise my notes and thoughts on the project, capturing lessons learned and ideas for exploration; after writing from the [DevLog](devlog.md).

This should serve as a source for a more structured, technical and formal writing in the future.

**28 November 2026**

## Thoughts

I was thinking last night about this project, particularly the main classes (UML) design. I remember reading about the concept of ECS (Entity Component System). This made me think that this project could be a good opportunity to learn that by applying it.

I am just unsure of the (additional) complexity but I am thinking that when I need to run 1000+ "entities" (world participants or agents), the traditional OOP approach MIGHT struggle and I don't want to only find it out too late at that point.

So today, I work on the UML with ECS in mind. I already started with a composition approach and I am just thinking about the data storage aspect which crossed into the idea of relational databases and ERDs - which to my mind, they are somewhat, if not totally, connected.

### Initial Implementation Ideas

- Entity Array: integer-indexed array
- Component example will look like an accounting ledger; or some form of register of components used or applied to entities via composition.
- Perhaps it can be a similar concept with "adjacency matrix"?

For example, a **boolean matrix**:

| entity | component1 | component2 | component3 |
| ------ | ---------- | ---------- | ---------- |
| 1      | false      | true       | true       |
| 2      | true       | false      | true       |
| 3      | true       | true       | true       |

Then the "Rules" will be pure functions. Typical signature can include entity index/id and respective component data as arguments.

## Decisions and Directions

- **Direction:** Explore ECS (Entity Component System) as a way to learn and apply it to this project; the formal design and implementation are still to be worked out.
- **Focus:** Continue designing the simulation system, especially the `world`, `rules`, `entities`, and `components`.
- **Ideas to explore:** An integer-indexed entity array; a register or matrix for tracking which components belong to which entities; and rules implemented as pure functions that receive an entity index or ID and its relevant component data.

## Open Questions

- **Domain:** What are the core entities—the world's participants or agents? Let their definitions emerge as the domain is developed.
- **Structure and data:** How should entities, components, and rules fit together? If state is not stored in simulation/game objects in the OOP sense, where should it live?
- **Data representation:** Is a component register or matrix a suitable way to associate components with entities?
- **ECS and data modelling:** How is ECS related to relational databases and ERDs, if at all?
- **Scale and complexity:** Would a traditional OOP approach actually struggle with 1,000+ participants, and would ECS add more complexity than it is worth?

---

**(Date)**

## Thoughts

## Decisions and Directions

## Open Questions

---