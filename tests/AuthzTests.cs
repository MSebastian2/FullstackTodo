using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class AuthzTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _f;
    public AuthzTests(WebApplicationFactory<Program> f) => _f = f;

    [Fact]
    public async Task GetTodos_WithoutToken_Returns401()
    {
        var c = _f.CreateClient();
        var r = await c.GetAsync("/todos");
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, r.StatusCode);
    }
}
