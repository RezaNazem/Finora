# AGENTS.md

Guidelines for working in this project:

## Start New Task

1. Get the issue number from the user.
2. Read the issue details from `https://github.com/RezaNazem/Finora`.
3. Check the issue label.
   - If the label is not `patch`, `minor`, or `major`, stop and tell the user the label is invalid.
4. Create a new branch named `b<issueNumber>`.
5. When the work is complete, ask the user for confirmation before committing.
6. After the user confirms, create the commit message based on the issue label:
   - `major` → `fix @<issueNumber>`
   - `minor` → `feat @<issueNumber>`
   - `patch` → `feat! @<issueNumber>`
   
## project structure 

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
