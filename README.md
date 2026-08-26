# Smart Hospital Management System

1. Project Title & Overview

Smart Hospital Management System

This solution implements a hospital management back-end built with .NET 10 and C#. It exposes a RESTful ASP.NET Core Web API for managing patients, appointments, staff, billing, and related clinical workflows. The codebase follows a layered architecture separating domain, application logic, and infrastructure concerns to improve maintainability, testability, and extensibility.

2. Solution Architecture

The solution is organized into one Web API project and three class library projects that form a layered architecture. Typical project roles (adjust names to match the solution if different):

- Web API project (e.g., SmartHospital.Api)
  - Responsibility: HTTP endpoints, request/response models (DTOs), controller layer, authentication and authorization, input validation, OpenAPI/Swagger, hosting configuration and middleware pipeline.

- Domain project (Class Library) (e.g., SmartHospital.Domain)
  - Responsibility: core domain entities, value objects, domain-level enums, domain exceptions and basic domain rules. This project has no external dependencies and represents the single source of truth for business concepts.

- Application project (Class Library) (e.g., SmartHospital.Application)
  - Responsibility: service interfaces, use cases (application services), DTOs, commands and queries, and orchestration of domain logic. It defines boundaries and contracts used by the API and the infrastructure layer.

- Infrastructure project (Class Library) (e.g., SmartHospital.Infrastructure)
  - Responsibility: persistence (EF Core DbContext, repository implementations), migrations, external integrations (email, file storage, third-party APIs), concrete implementations of application interfaces, and DI registration extensions.

3. Tech Stack

- .NET 10
- C# 12 (or the C# version supported by .NET 10)
- ASP.NET Core Web API
- Entity Framework Core (EF Core) for ORM and migrations
- SQL Server (local or managed instance) as the primary relational datastore
- JWT (JSON Web Tokens) Authentication for securing endpoints
- Groq AI API for AI-powered capabilities (example: triage suggestions, natural language summaries). The solution provides integration points but requires a Groq API key configured at runtime.

4. Configuration Setup

1. At the repository root there is an example configuration file named appsettings.Example.json. Do not commit secrets into source control.
2. Create a local configuration file by copying the example file to appsettings.json:

   - Windows / PowerShell:

	 copy .\appsettings.Example.json .\appsettings.json

   - macOS / Linux:

	 cp ./appsettings.Example.json ./appsettings.json

3. Edit appsettings.json and update values for:
   - ConnectionStrings: set the SQL Server connection string (Server, Database, User Id, Password or use Integrated Security)
   - Jwt: set the Issuer, Audience, and Secret (store the secret securely in production)
   - Groq: set ApiKey and any endpoint configuration
   - Any other environment-specific settings (logging, third-party credentials)

Note: The repository .gitignore intentionally ignores appsettings.json to prevent accidentally committing sensitive values. Keep appsettings.Example.json in source control as the template.

5. Database Migrations & Setup

This project uses EF Core migrations in the Infrastructure project. The examples below assume the infrastructure project is named SmartHospital.Infrastructure and the API project is SmartHospital.Api. Replace these names with the actual project names if different.

1. Ensure the CLI tools are available and restore packages:

   dotnet restore

2. Add a migration (from repository root):

   dotnet ef migrations add InitialCreate --project SmartHospital.Infrastructure --startup-project SmartHospital.Api --output-dir Migrations

3. Apply migrations to the configured database:

   dotnet ef database update --project SmartHospital.Infrastructure --startup-project SmartHospital.Api

4. If using SQL Server locally, verify the connection string in appsettings.json and ensure the database server is reachable. For automated environments, prefer applying migrations at deployment time or via CI/CD pipelines.

6. How to Run the API

1. Using Visual Studio
   - Open SmartHospital.slnx in Visual Studio 2026.
   - Ensure the Web API project is set as the startup project.
   - Build the solution and run (F5) or Start Without Debugging (Ctrl+F5).

2. Using the .NET CLI
   - From the repository root, run (replace project path if different):

	 dotnet run --project SmartHospital.Api

3. Verify
   - After startup, API endpoints are typically available at https://localhost:5001 or http://localhost:5000 depending on your launch settings.
   - Swagger / OpenAPI UI is usually available at /swagger when enabled in development.

7. Key Features & AI Integration

- Core features:
  - Patient management (create, update, search)
  - Appointment scheduling and calendar integration
  - Staff and role management with JWT-based authentication and role-based authorization
  - Billing and invoices endpoints
  - Audit logging and basic telemetry hooks

- AI Integration (Groq AI API):
  - The solution includes an integration point in the Infrastructure layer for calling Groq AI APIs. Typical uses:
	- Clinical note summarization
	- Suggesting triage categories or appointment prioritization
	- Intelligent search and semantic querying over patient notes
  - Configure the Groq API key in appsettings.json (or environment variables) under the Groq section. Example environment variable name: GROQ_API_KEY.
  - Ensure calls to external AI services are performed asynchronously and protected with retries, timeouts, and circuit-breaker patterns where appropriate.

Notes and Recommendations

- Secrets & production: use managed secret stores (Azure Key Vault, AWS Secrets Manager, or environment variables) for JWT secrets, database credentials, and API keys in production.
- CI/CD: apply database migrations as part of a controlled deployment pipeline and run integration tests against a disposable database instance when possible.
- Tests: keep unit tests focused on the Application and Domain projects; use test doubles (mocks/fakes) for external dependencies.

If you want, I can add example launch profiles, a sample appsettings.Example.json, or a Make/PowerShell script to simplify common tasks.
