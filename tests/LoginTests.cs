using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class LoginTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _f;
    public LoginTests(WebApplicationFactory<Program> f) => _f = f;

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        var c = _f.CreateClient();
        var email = $"ci_user_{Guid.NewGuid():N}@example.com"; // unique each run

        // create a known user
        var reg = await c.PostAsJsonAsync("/auth/register", new { email, password = "goodpass" });
        reg.EnsureSuccessStatusCode();

        // wrong password should be 401
        var bad = await c.PostAsJsonAsync("/auth/login", new { email, password = "nope" });
        Assert.Equal(HttpStatusCode.Unauthorized, bad.StatusCode);
    }
}
