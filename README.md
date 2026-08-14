# Wildlife (DDD Template)

A concise .NET 10 DDD template implementing common patterns and infrastructure to bootstrap new projects quickly.

This template includes:
- Layered DDD structure: API, Application, Domain, Infrastructure
- MediatR pipeline behaviors (example: AuditBehavior)
- Audit logging persisted with the application's UnitOfWork (AuditLog entity + IAuditLogRepository)
- Domain events with a dispatcher integrated into the DbContext
- ASP.NET Core Identity integration (User entity + IdentityDbContext)
- Rate limiting and request-scoped services
- Example feature: Register endpoint (sample command + handler + tests)

Quick start

1. Clone the repository

   git clone <your-repo-url>
   cd Wildlife

2. Update configuration

- Edit API/appsettings.Development.json (or appsettings.json) to set the Default connection string and other configuration values.

3. Run database migrations

- From the solution root (where Wildlife.slnx is located) run EF Core migrations for the Infrastructure project that contains AppDbContext. Example using dotnet CLI:

  dotnet ef migrations add InitialCreate -p Infrastructure -s API
  dotnet ef database update -p Infrastructure -s API

4. Build and run

  dotnet build
  dotnet run --project API

Project structure (overview)

- API/
  - ASP.NET Core Web API entrypoint, DI composition (DependencyInjection.cs), controllers, middleware configuration (rate limiting, auth).

- Application/
  - Application layer with MediatR handlers, pipeline behaviors (AuditBehavior), interfaces (IUnitOfWork, IUserContext, IAuditLogRepository), DTOs, and feature folders (e.g., Auth/Register).

- Domain/
  - Core domain entities (AuditLog, User), value objects, domain events, and small domain-level types.

- Infrastructure/
  - Implementations for persistence (AppDbContext), repositories (e.g., AuditLogRepository), services (UserContext), and DI wiring. Contains EF Core configurations and the domain event dispatcher.

Key patterns & how they work

- Auditing
  - AuditBehavior builds an AuditLog entity and calls IAuditLogRepository.Add() during the MediatR pipeline.
  - AuditLog entries are added to the same scoped AppDbContext so they are persisted when UnitOfWork.SaveChangesAsync() is called, ensuring atomic commits with domain changes.

- UnitOfWork & DbContext
  - AppDbContext implements IUnitOfWork and encapsulates EF Core persistence.
  - Domain events are dispatched from SaveChangesAsync after the initial SaveChanges, following the existing dispatch flow in the template. Adjust ordering if you need a different semantics.

- Domain events
  - Domain events are collected by entities/aggregates and dispatched by IDomainEventDispatcher after SaveChanges. Handlers can execute work that follows domain lifecycle changes.

- Rate limiting
  - The template includes middleware/configuration to apply rate limiting per route or globally. See API startup for configuration examples.

- Identity
  - AppDbContext extends IdentityDbContext and provides basic User integration. Ready to customize for your authentication requirements.

Extending the template

- Add new features under Application/Features as CQRS-style commands/queries with handlers.
- Wire new repositories in Infrastructure and register them in Infrastructure/DependencyInjection.cs using Scoped lifetime to ensure request-scope behavior.
- Use MediatR pipeline behaviors to add cross-cutting concerns (validation, auditing, logging, metrics).

Tests

- There are example tests around the Register endpoint. Use your test runner (dotnet test) to run the test projects.

Notes & recommendations

- Keep AppDbContext scoped and register repositories as scoped so everything participates in a single request transaction.
- Prefer repository.Add(entity) without immediate SaveChanges to allow the UnitOfWork to commit everything together.
- If you need audit logs in a separate store, implement an explicit transaction strategy or outbox to guarantee consistency.

Contributing

This repository is intended as a personal template. Feel free to adapt it to your needs. If you publish it publicly as a template, include a LICENSE file and update the README with any usage constraints.

Contact

For usage questions, adapt this template to your project conventions and adjust the DI and persistence wiring accordingly.

