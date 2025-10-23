# 01 Clean Architecture Principles

## Architectural Principles

Architectural Principles are the rules and guidelines that drive a specific software architecture such as:

- Maintainability
- Testability
- Loose coupling

These are the qualities to archive and to enforce by design.
Some of the design principles to enforce are:

- Separation of concerns
- Encapsulation
- Dependency Inversion
- Explicit dependencies
- Single responsibility
- DRY (Don't Repeat Yourself)
- Persistence Ignorance
- Bounded contexts

### Dependency Inversion

![dependency_inversion_diagram](/docs/resources/dependency_inversion_diagram.svg)

Dependency inversion is an important principle of the clean architecture and is important to highlight how the flow of dependencies looks like.

- Dependencies flow inward, meaning that the external layers of the application depend on the deeper parts.
- Inner layers define interfaces, the core defines abstractions that outer layers override and use at will.
- Outer layers implement interfaces defined at the core.
- The reference can be one level deeper.

