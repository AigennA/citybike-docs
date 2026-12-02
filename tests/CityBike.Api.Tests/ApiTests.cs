using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CityBike.Api.Tests;

public record PriceResponse(int Seconds, decimal Price);

public class ApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]

    //Cykel 99 finns inte, så svaret ska vara 404
    public async Task GetBike_UnknownId_ReturnsNotFound()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/bikes/99");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]

    //61 sekunder är två påbörjade minuter: 10 + 2 x2,50 = 15 kr.
    public async Task GetPrice_61Seconds_Returns15()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/price?seconds=61");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        PriceResponse? body = await response.Content.ReadFromJsonAsync<PriceResponse>();

        Assert.NotNull(body);
        Assert.Equal(15m, body.Price);
    }

        [Fact]

        //Negative tid är fel indata, så svaret ska vara 400
    public async Task GetPrice_NegativeSeconds_ReturnsBadRequest()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/price?seconds=-5");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]

    // T11: utann nyckel får man inte se kundlista, svaret 401
    public async Task GetAdminCustomers_WithoutKey_ReturnsUnauthorized()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/admin/customers");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

       // Med rätt nyckel ska kundlistan visas...
    [Fact]
    public async Task GetAdminCustomers_WithKey_ReturnsOk()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin/customers");
        request.Headers.Add("X-Api-Key", "test-admin-key");

        HttpResponseMessage response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        string[]? customers = await response.Content.ReadFromJsonAsync<string[]>();

        Assert.NotNull(customers);
        Assert.Contains("Anna Svensson", customers);
    }
}
