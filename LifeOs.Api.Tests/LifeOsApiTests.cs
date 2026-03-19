using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace LifeOs.Api.Tests;

public class LifeOsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public LifeOsApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Dashboard_ReturnsSuccess()
    {
        var response = await _client.GetAsync("/api/lifeos/dashboard");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CheckIn_ReturnsPlanUpdate()
    {
        using var content = JsonContent.Create(new
        {
            availableMinutes = 90,
            energyLevel = 6
        });

        var response = await _client.PostAsync("/api/lifeos/check-in", content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Plan updated successfully", body);
    }
}
