# Tests — xUnit Integration Tests

**Path**: `tests`  
**Framework**: xUnit + `Microsoft.AspNetCore.Mvc.Testing` (in‑process integration tests)  
**Target app**: `backend/Day2-afternoon` (ASP.NET Core Minimal API, .NET 8)

---

## Prerequisites
- .NET SDK 8.0.x

---

## How to run

From the repo root:
```powershell
dotnet test .\FullStackTodo.sln
```
Run a single project:
```powershell
dotnet test .	ests\Day2.Tests.csproj
```
Filter by test class or method:
```powershell
dotnet test .	ests\Day2.Tests.csproj --filter FullyQualifiedName~LoginTests
```

> Tip: Tests boot the API in‑process using `WebApplicationFactory<Program>`. No need to run the backend separately.

---

## What is covered

- **AuthAndTodosTests** — happy path: register → login (JWT) → CRUD `/todos`
- **AuthzTests** — unauthorized access returns 401 (e.g., `GET /todos` without token)
- **LoginTests** — wrong password returns 401 (uses a **unique email per run**)

---

## Test pattern (example)

```csharp
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class ExampleTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    public ExampleTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task Health_ReturnsOk()
    {
        var client = _factory.CreateClient();
        var res = await client.GetAsync("/health");
        res.EnsureSuccessStatusCode();
    }
}
```

Authenticated call helper (pattern used in tests):
```csharp
var email = $"u_{Guid.NewGuid():N}@example.com";
var c = _factory.CreateClient();

// register + login
var reg = await c.PostAsJsonAsync("/auth/register", new { email, password = "pass1234" });
reg.EnsureSuccessStatusCode();
var login = await c.PostAsJsonAsync("/auth/login", new { email, password = "pass1234" });
login.EnsureSuccessStatusCode();
var token = (await login.Content.ReadFromJsonAsync<dynamic>()).token.ToString();

// attach token
c.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

// act
var todos = await c.GetAsync("/todos");
Assert.Equal(HttpStatusCode.OK, todos.StatusCode);
```

---

## Project setup notes

- The API project exposes `public partial class Program { }` (outside any namespace).  
  This is required so `WebApplicationFactory<Program>` can find the entry point.
- The test project **references** the API project in its `.csproj`. (Already set in this repo.)
- EF Core migrations run automatically on startup; tests do not need EF CLI steps.

---

## Data isolation

- Tests use **unique emails** (e.g., `Guid.NewGuid()`) to avoid collisions in the SQLite DB.
- If you re‑run tests and see `409 Conflict` on `/auth/register`, it likely means the email was reused—ensure you generate a new one.

---

## Troubleshooting

- **“Program not found” / `WebApplicationFactory<Program>` errors**  
  Ensure the API defines `public partial class Program { }` and the test project references the API project.
- **409 on register**  
  Email already exists from a previous run; generate a unique email.
- **401 on authorized endpoints**  
  Missing Bearer token. Make sure you log in during the test and set  
  `client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);`
- **CORS**  
  Not applicable to in‑process tests (CORS is a browser concern).

---

## Nice to have (optional)

- **Coverage**: add `coverlet.collector` to the test project and run `dotnet test /p:CollectCoverage=true`.
- **Parallelism**: xUnit runs tests in parallel by default. If DB contention ever appears, use `[Collection]` or disable parallelism via `xunit.runner.json`.
