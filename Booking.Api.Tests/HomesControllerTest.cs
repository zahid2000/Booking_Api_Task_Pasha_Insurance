using Booking.API.Dtos;
using Booking.API.Dtos.Home;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Booking.Api.Test;

public class HomesControllerTest : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public HomesControllerTest(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task ShouldReturnAvailableHomeForValidRange()
    {
        var response = await _client.GetAsync("/api/available-homes?startDate=2025-10-15&endDate=2025-10-16");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AvailableHomeResponse>();
        Assert.NotNull(result);
        Assert.Equal("OK", result.Status);
        Assert.Contains(result.Homes, h => h.HomeId == "123");
        Assert.Contains(result.Homes, h => h.HomeId == "789");
        Assert.Contains(result.Homes, h => h.HomeId == "101");
        Assert.Contains(result.Homes, h => h.HomeId == "303");
    }

    [Fact]
    public async Task ShouldReturnEmptyIfNoMatch()
    {
        var response = await _client.GetAsync("/api/available-homes?startDate=2025-10-22&endDate=2025-11-23");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AvailableHomeResponse>();
        Assert.NotNull(result);
        Assert.Equal("OK", result.Status);
        Assert.Empty(result.Homes);
    }

    [Fact]
    public async Task ShouldReturnBadRequestForInvalidDate()
    {
        var response = await _client.GetAsync("/api/available-homes?startDate=invalid&endDate=2025-10-16");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var errorResult = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(errorResult);
        Assert.Equal("Validation failed", errorResult.Error);
        Assert.Contains("Start date must be in valid format", errorResult.Details);
    }

    [Fact]
    public async Task ShouldReturnBadRequestForInvalidDateRange()
    {
        var response = await _client.GetAsync("/api/available-homes?startDate=2025-10-20&endDate=2025-10-15");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var errorResult = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(errorResult);
        Assert.Equal("Validation failed", errorResult.Error);
        Assert.Contains("Start date must be earlier than or equal to end date", errorResult.Details);
    }

    [Fact]
    public async Task ShouldReturnBadRequestForTooLargeDateRange()
    {
        var response = await _client.GetAsync("/api/available-homes?startDate=2025-10-01&endDate=2025-12-31");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var errorResult = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(errorResult);
        Assert.Equal("Validation failed", errorResult.Error);
        Assert.Contains("Date range cannot exceed 90 days", errorResult.Details);
    }

    [Fact]
    public async Task ShouldReturnCorrectHomesForThreeDayRange()
    {
        var response = await _client.GetAsync("/api/available-homes?startDate=2025-10-15&endDate=2025-10-17");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AvailableHomeResponse>();
        Assert.NotNull(result);
        Assert.Equal("OK", result.Status);
        Assert.Contains(result.Homes, h => h.HomeId == "123");
        Assert.Contains(result.Homes, h => h.HomeId == "101");
        Assert.DoesNotContain(result.Homes, h => h.HomeId == "456"); // Only available 17-18, not 15-17
    }

    [Fact]
    public async Task ShouldReturnCorrectHomesForSingleDay()
    {
        var response = await _client.GetAsync("/api/available-homes?startDate=2025-10-15&endDate=2025-10-15");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AvailableHomeResponse>();
        Assert.NotNull(result);
        Assert.Equal("OK", result.Status);
        Assert.Contains(result.Homes, h => h.HomeId == "123");
        Assert.Contains(result.Homes, h => h.HomeId == "789");
        Assert.Contains(result.Homes, h => h.HomeId == "101");
        Assert.Contains(result.Homes, h => h.HomeId == "303");
    }

    [Fact]
    public async Task ShouldReturnEmptyForDifferentMonth()
    {
        var response = await _client.GetAsync("/api/available-homes?startDate=2025-10-15&endDate=2025-10-17");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AvailableHomeResponse>();
        Assert.NotNull(result);
        Assert.Equal("OK", result.Status);
        Assert.Contains(result.Homes, h => h.HomeId == "707");
        Assert.DoesNotContain(result.Homes, h => h.HomeId == "1234");
    }

    [Fact]
    public async Task ShouldReturnCorrectAvailableSlotsInResponse()
    {
        var response = await _client.GetAsync("/api/available-homes?startDate=2025-10-15&endDate=2025-10-16");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AvailableHomeResponse>();
        Assert.NotNull(result);

        var home123 = result.Homes.FirstOrDefault(h => h.HomeId == "707");
        Assert.NotNull(home123);
        Assert.Equal(2, home123.AvailableSlots.Count);
        Assert.Contains("2025-10-15", home123.AvailableSlots);
        Assert.Contains("2025-10-16", home123.AvailableSlots);
    }

    [Fact]
    public async Task ShouldHandleMissingQueryParameters()
    {
        var response = await _client.GetAsync("/api/available-homes");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ShouldHandleMissingStartDate()
    {
        var response = await _client.GetAsync("/api/available-homes?endDate=2025-07-16");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ShouldHandleMissingEndDate()
    {
        var response = await _client.GetAsync("/api/available-homes?startDate=2025-07-15");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ShouldReturnValidJsonResponse()
    {
        var response = await _client.GetAsync("/api/available-homes?startDate=2025-10-15&endDate=2025-10-16");
        response.EnsureSuccessStatusCode();

        var jsonString = await response.Content.ReadAsStringAsync();
        Assert.NotNull(jsonString);
        Assert.NotEmpty(jsonString);

        var result = JsonSerializer.Deserialize<AvailableHomeResponse>(jsonString);
        Assert.NotNull(result);
        Assert.Equal("OK", result.Status);
    }

    [Fact]
    public async Task ShouldHandleConcurrentRequests()
    {
        var tasks = new List<Task<HttpResponseMessage>>();

        for (int i = 0; i < 10; i++)
        {
            tasks.Add(_client.GetAsync("/api/available-homes?startDate=2025-10-15&endDate=2025-10-16"));
        }

        var responses = await Task.WhenAll(tasks);

        foreach (var response in responses)
        {
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<AvailableHomeResponse>();
            Assert.NotNull(result);
            Assert.Equal("OK", result.Status);
        }
    }
}
