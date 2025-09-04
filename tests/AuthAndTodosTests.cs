using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class AuthAndTodosTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    public AuthAndTodosTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task Register_Login_CRUD_Todos_Works()
    {
        var client = _factory.CreateClient();

        var reg = await client.PostAsJsonAsync("/auth/register",
            new { email = $"e2e{Guid.NewGuid():N}@example.com", password = "test1234" });
        reg.EnsureSuccessStatusCode();

        var auth = await reg.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(auth);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth!.token);

        var create = await client.PostAsJsonAsync("/todos", new { title = "Day7 todo" });
        create.EnsureSuccessStatusCode();
        var todo = await create.Content.ReadFromJsonAsync<TodoDto>();
        Assert.NotNull(todo);
        var id = todo!.id;

        var list = await client.GetAsync("/todos");
        list.EnsureSuccessStatusCode();
        var items = await list.Content.ReadFromJsonAsync<TodoDto[]>();
        Assert.Contains(items!, t => t.id == id);

        var put = await client.PutAsJsonAsync($"/todos/{id}", new { isComplete = true });
        put.EnsureSuccessStatusCode();
        var updated = await put.Content.ReadFromJsonAsync<TodoDto>();
        Assert.True(updated!.isComplete);

        var del = await client.DeleteAsync($"/todos/{id}");
        Assert.Equal(System.Net.HttpStatusCode.NoContent, del.StatusCode);
    }

    private sealed record AuthResponse(string token, string email, int id);
    private sealed record TodoDto(int id, string title, bool isComplete);
}
