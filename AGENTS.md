# AGENTS.md

Guidelines for working in this project:

- Follow the existing layered structure:
  - `Finora.Domain` for core domain concepts, value objects, use cases, and domain exceptions.
  - `Finora.Application` for application services, DTOs, ports, and business orchestration.
  - `Infrastructure.Finora.DB` for database entities, EF configurations, repositories, and unit-of-work implementations.
  - `Finora.Rest` for API controllers, middleware, and HTTP configuration.
  - `Finora.Mapper` for mapping-related code.

- The codebase currently uses `ProjectName` as a placeholder folder name inside multiple layers. When adding a new business area, create a matching feature folder in each relevant layer using the short business code or abbreviation.

- Example: if implementing the Account System, create an `ACC` folder in the appropriate layer(s) such as:
  - `Finora.Domain/ACC`
  - `Finora.Application/ACC`
  - `Infrastructure.Finora.DB/ACC`

- Keep feature code grouped by business area instead of scattering it across unrelated folders.
- Reuse the existing naming style and folder conventions when adding new files.
