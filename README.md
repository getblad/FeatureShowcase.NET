# FeatureShowcase (.NET 10 / C# 14) — demo app for the slides

This repo is a small ASP.NET Core **Minimal API** that demonstrates:

- OpenAPI generation (`AddOpenApi` / `MapOpenApi`)
- Keyed services (DI) + `[FromKeyedServices]`
- `TimeProvider` (+ unit testing with `FakeTimeProvider`)
- C# primary constructors
- C# 14 extension members
- C# 14 `field` keyword (field-backed properties)
- `ValueTask<T>` (with "complete synchronously" fast path)

## Prereqs

- .NET **10** SDK
- (Recommended) Visual Studio 2026+ or VS Code + C# Dev Kit

## Run

```bash
cd src/FeatureShowcase.Api
dotnet restore
dotnet run
```

Then open:

- `http://localhost:5000/openapi/v1.json` (OpenAPI document)
- `http://localhost:5000/demo` (links to endpoints)

## Tests

```bash
cd tests/FeatureShowcase.Tests
dotnet test
```

## Notes

- C# 14 features (extension members, `field` keyword) may require preview language mode.
  This repo sets `<LangVersion>preview</LangVersion>`.