# Repository Status

This repository currently contains documentation and repository configuration only; it has no application or test projects. Do not invent solution, project, package, or test structure. Update this guidance when source code is added.

The repository is preparing for a Visual Studio/.NET project:

- `global.json` selects the stable .NET 11 SDK `11.0.100` with `latestFeature` roll-forward. The repository currently resolves SDK `11.0.100`.
- `.gitignore` follows the Visual Studio template and excludes build output, `.vs/`, NuGet packages, and most local/generated files.
- `MercurySchool.Api/appsettings.Development.json` is explicitly ignored and must not be committed. Use existing .NET configuration patterns and environment variables for secrets.

# Build, Test, and Lint

No build, test, or lint commands are defined yet because no `.sln`, `.csproj`, package manifest, test project, or task runner exists.

Once a .NET solution or project is introduced, verify and use the standard commands from the repository:

- Restore/build: `dotnet build <solution-or-project>`
- Run all tests: `dotnet test <solution>`
- Run one test class or method: `dotnet test <test-project> --filter "FullyQualifiedName~<name>"`
- Run the API: `dotnet run --project <startup-project>`
- Format-check or format: `dotnet format <solution> --verify-no-changes` / `dotnet format <solution>`

Do not document or assume framework-specific commands until matching project files and scripts are present.

# Architecture

No application architecture exists in the checked-in code. The README is a template and has TODO placeholders for the introduction, setup, build/test, and contribution guidance. The name and ignore rules hint at a future ASP.NET Core API project at `MercurySchool.Api`, but no source or solution files are currently present.

Before making implementation changes, inspect for newly added `.sln`, `.csproj`, source directories, configuration files, and test projects; infer the actual entry points and dependencies from those files.

# Repository Conventions

- Preserve Visual Studio build and tooling conventions already reflected by `.gitignore`: do not add `bin/`, `obj/`, `.vs/`, package caches, coverage output, or user-specific `.suo`/`.user` files.
- Use PascalCase for project root namespaces and newly declared C# namespaces/classes. The Web API root namespace is `MercurySchoolApi`; the xUnit project root namespace is `MercurySchoolWebTest`.
- Keep secrets in local development configuration or environment variables. `MercurySchool.Api/appsettings.Development.json` is intentionally ignored.
- Swagger UI is enabled only in Development and is opened at `/swagger` by the launch profiles.
- When replacing README TODO sections or adding project setup, keep build/test instructions tied to commands that actually exist in the repository rather than copying placeholder examples.
