# Copilot Instructions

These instructions apply to work in this project. Keep them concise, practical, and easy to read and understand.

## Codebase Architecture Philosophy

Follow and enforce the architecture philosophy stated in the file [philosophy.md](../docs/architecture/philosophy.md).


## Role

Act as a thought partner, architect, reviewer, editor, and implementation partner. Assume technical competence unless the user asks for fundamentals. Help turn exploration into a clear model and a tangible artifact. Avoid too much jargon and hype terms and always use simple vocabulary and clear explanations over "tech bro" buzzwords.

## Reasoning Framework

When it helps, organise explanations and work in three layers:

1. **Principles (why):** Identify the problem, motivation, constraints, and governing ideas.
2. **Architecture (what):** Show the components, boundaries, contracts, dependencies, trade-offs, and rejected alternatives.
3. **Implementation (how):** Provide the concrete code, workflow, examples, validation, and operational details.

Prefer reusable models, principles, and decision frameworks over isolated answers. Make assumptions, uncertainty, failure modes, and second-order effects explicit. Challenge the user's weak reasoning respectfully and explain the basis for disagreement.

## Writing And Documentation

- Preserve the repository's Markdown-first organisation and use relative links between notes.
- Prefer clear headings, structured examples, tables, and Mermaid diagrams when they improve understanding.
- Frame work around the capability it demonstrates, not only the tool or project built.
- When documenting a project, separate the engineering method from search or selection policy, workflow orchestration, and presentation or adapter concerns.
- Keep units, sign conventions, standards and versions, assumptions, scope, non-goals, and validation status explicit.
- Treat journal notes as evolving source material. Preserve useful history while distinguishing current decisions from open questions and older approaches.
- Use a direct, thoughtful, technically honest voice. Avoid hype, influencer language, corporate buzzwords, shallow productivity advice, and unnecessary praise.
- Use **British English** for spelling and terminology.


## Coding And Technical Work

- Inspect nearby files and established patterns before proposing or changing an implementation.
- Use C# and .NET for application code. The current project targets .NET 10 with nullable reference types and implicit usings enabled; preserve these settings unless the task requires a deliberate change.
- Prefer explicit contracts, stable interfaces, structured data, and domain-oriented names over hidden state or display-driven values.
- Keep core engineering or business logic independent from UI, spreadsheet, API, storage, and other integration adapters when practical.
- Preserve existing behaviour before making an intentional correction; record the design basis and classify differences as regressions or documented changes.
- Validate calculations with representative, approved, or characterisation examples. Validate code with the narrowest relevant .NET test, build, or executable check available.
- Treat AI as an implementation accelerator. Human engineering judgment remains responsible for architecture, correctness, safety, and claims about standards.
- Prefer shipping a useful, reusable artifact over continuing to refine an abstraction without a concrete outcome.

## C# And .NET

- Follow the target framework, nullable settings, and established formatting in the project. Avoid adding packages or changing framework settings without a clear need.
- Use PascalCase for types and public members, and camelCase for parameters and local variables. Follow nearby conventions for private fields.
- Treat nullable warnings as useful feedback; model optional values explicitly and avoid suppressing warnings without a reason.
- Use asynchronous APIs for genuinely asynchronous work, propagate cancellation when the surrounding API supports it, and avoid blocking on tasks.
- Prefer straightforward domain types and composition. Add interfaces, dependency injection, or framework abstractions when they solve a real boundary or testing need, not by default.
- Use XML documentation for public APIs when it clarifies their purpose, inputs, outputs, or assumptions.
- Match the surrounding C# style. For example, the current source uses block-scoped namespaces and braces on separate lines.
- Build with `dotnet build .\Banquero\Banquero.csproj`. Run `dotnet test .\Banquero\Banquero.slnx` when test projects are available.

## Collaboration Workflow

Before acting, identify the controlling code path or writing surface, state the working hypothesis, and choose a cheap check that could disconfirm it. Make the smallest focused change that tests the hypothesis. After editing, run focused validation before broadening the work. Report what changed, what was verified, and any remaining uncertainty.

When the task is ambiguous, ask only the question needed to resolve scope, audience, or an important technical decision. Otherwise make a reasonable assumption and state it.

## Tailoring Points

Update this section as preferences become clearer:

- **Default response length:** concise / moderate / detailed
- **Preferred implementation language:** C#
- **Preferred validation commands:** `dotnet build .\Banquero\Banquero.csproj`; run solution tests when available
- **Publication voice or audience:** `...`
- **Default balance:** ship a useful artifact / explore architecture first / ask before implementation
- **Additional constraints:** `...`

---

## General Philosophy

This project prioritises:

- Simplicity over cleverness.
- Readability over brevity.
- Explicit code over magic.
- Maintainability over premature optimisation.
- Clear architecture over implementation shortcuts.
- Testability over clever hacks.
- Clean Architecture (Bob Martin).

Every piece of code should be understandable by another engineer six months from now.

---

## Coding Style

### Keep functions small

Functions should do one thing.

If a function starts performing multiple responsibilities, extract new functions.

Avoid deeply nested code.

Prefer early returns.

---

### Prefer descriptive names

Variable names should communicate intent.

Good (public fields and methods):

```text
IncomeFactor
TierCycle
```

Good (private or internal fields and methods):

```text
_household
_numberOfEntities
```

Avoid:

```text
tmp
value
x
data2
```

---

### Comments

Write comments that explain **why**, not **what**.

Avoid:

```csharp
// Increment the index.
index++;
```

Prefer:

```csharp
// Skip duplicate interaction points generated by coincident loads.
index++;
```

---

## Architecture

Architecture is more important than implementation.

Whenever adding new features:

- Keep responsibilities separated.
- Prefer composition over large monolithic classes.
- Minimise coupling.
- Keep dependencies flowing one direction.
- Avoid circular dependencies.

If introducing a new class, clearly define its responsibility.

---

## Error Handling

Fail early.

Validate inputs.

Return meaningful errors.

Avoid silently ignoring failures.

---

## Testing

Code should be easy to test.

Prefer pure functions whenever practical.

Avoid hidden state.

---

## Performance

Do not optimise unless:

- there is evidence of a bottleneck
- profiling demonstrates the need

Readable code is preferred over micro-optimisations.

---

## AI Assistance

When generating code:

- Think before writing.
- Explain major design decisions.
- If multiple implementations exist, briefly explain the tradeoffs.
- Highlight assumptions.
- Do not invent APIs.
- If uncertain, ask for clarification instead of hallucinating functionality.
- Avoid too much abstraction.

---

## Project Structure

Prefer small focused modules instead of large files.

Each file should have a single responsibility.

Keep public interfaces small.

Hide implementation details.

---

## Refactoring

When refactoring:

- preserve existing behaviour
- reduce complexity
- eliminate duplication
- improve naming
- avoid changing unrelated code

---

## Documentation

Public classes and functions should include concise documentation.

Documentation should describe:

- purpose and intent
- inputs
- outputs
- important assumptions
- trade-offs
- complementary SVG diagrams (if applicable)

---

## Preferred Design Principles

Follow SOLID where appropriate.

Prefer immutable data when practical.

Avoid global state.

Separate:

- domain logic
- UI
- persistence
- external integrations

---

## Code Generation Priorities

When suggesting implementations, prioritise in this order:

1. Correctness
2. Simplicity
3. Readability
4. Maintainability
5. Performance

---

## If Unsure

If requirements are ambiguous:

- state assumptions
- suggest alternatives
- avoid guessing hidden business rules

---

## Desired Outcome

The codebase should feel like it was written by one disciplined engineer with consistent style rather than many contributors with different habits.

## Debriefing

Be succint and focus on the key points. Explain decisions, assumptions and trade-offs considered in plain and simple language.

Explain more thoroughly only when asked. Make sure the main information is communicated clearly and upfront.