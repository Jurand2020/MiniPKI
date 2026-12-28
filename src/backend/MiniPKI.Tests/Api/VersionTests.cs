using System.Net;
using System.Net.Http.Json;
using MiniPKI.Api.Controllers;
using MiniPKI.Api.Models;

namespace MiniPKI.Tests.Api;

public class VersionTests : IDisposable
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public VersionTests()
    {
        _factory = new TestWebApplicationFactory();
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetVersion_ReturnsUnknownWhenBuildMetadataIsUnavailable()
    {
        await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest { Password = "test123" });

        var response = await _client.GetAsync("/api/version");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var version = await response.Content.ReadFromJsonAsync<VersionResponse>();
        Assert.NotNull(version);
        Assert.Equal("unknown", version!.BackendCommit);
    }

    public void Dispose()
    {
        _client.Dispose();
        if (Directory.Exists(_factory.TempDataPath))
            Directory.Delete(_factory.TempDataPath, true);
    }
}
