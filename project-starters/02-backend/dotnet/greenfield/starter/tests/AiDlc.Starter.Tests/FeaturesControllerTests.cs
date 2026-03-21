using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AiDlc.Starter.Tests;

/// <summary>
/// Integration tests for the Features API.
/// Uses WebApplicationFactory to spin up an in-memory test server.
/// </summary>
public class FeaturesControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public FeaturesControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithSeededData()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/features");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var features = await response.Content.ReadFromJsonAsync<List<FeatureDto>>();
        features.Should().NotBeNull();
        features!.Count.Should().BeGreaterOrEqualTo(2);
    }

    [Fact]
    public async Task GetById_WithInvalidId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/v1/features/nonexistent");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_ReturnsCreatedWithLocation()
    {
        // Arrange
        var request = new { Name = "Test feature", IsEnabled = true };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/features", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var created = await response.Content.ReadFromJsonAsync<FeatureDto>();
        created.Should().NotBeNull();
        created!.Name.Should().Be("Test feature");
    }

    [Fact]
    public async Task HealthCheck_ReturnsHealthy()
    {
        var response = await _client.GetAsync("/health");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    // DTO record must match the API's shape
    private record FeatureDto(string Id, string Name, bool IsEnabled);
}
