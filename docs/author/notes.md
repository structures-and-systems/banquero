---
type: Reference
title: Project Notes
description: Author's raw notes and thoughts on the project, including lessons learned and ideas for exploration.
tags: [notes, scratch, learning, ideas]
status: live
generated: User
---

# Project Notes

**28 November 2026**

## Thoughts

I was thinking last night about this project, particularly the main classes (UML) design. I remember reading about the concept of ECS (Entity Component System). This made me think that this project could be a good opportunity to learn that by applying it.

I am just unsure of the (additional) complexity but I am thinking that when I need to run 1000+ "entities" (world participants or agents), the traditional OOP approach MIGHT struggle and I don't want to only find it out too late at that point.

So today, I work on the UML with ECS in mind. I already started with a composition approach and I am just thinking about the data storage aspect which crossed into the idea of relational databases and ERDs - which to my mind, they are somewhat, if not totally, connected.

## Decisions and Directions

- I am going for ECS. I don't know the formal design and implementation of it but I want to explore and learn.
- I don't yet have the specific definition of the core entities (these the `world`'s participants or agents) but they will come out as I work on the domain.
- I am currently focused on the simulation system: the `world`, `rules`, abstract `entities` and `components`.

## Open Questions

- How do I tie them together?
- If I am not storing state within simulation/game objects in an OOP sense, I presume I need some kind of centralised data storage.
- Thinking about data led me to think about ERD. My impression of ECS is it behaves somewhat similar to relational databases. I could be wrong.

---

**(Date)**

## Thoughts

## Decisions and Directions

## Open Questions

---