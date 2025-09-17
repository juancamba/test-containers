using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using testapi.Data;
using Xunit;

namespace testv6;

public class ItemsControllerIntegrationTest 
    : IClassFixture<IntegrationTestWebAppFactory>
{
    private readonly HttpClient _client;

    public ItemsControllerIntegrationTest(IntegrationTestWebAppFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetItems_ReturnsSeededItems()
    {
        // Act
        var response = await _client.GetAsync("/api/items");
        response.EnsureSuccessStatusCode();

        var items = await response.Content.ReadFromJsonAsync<List<Item>>();

        // Assert
        Assert.NotNull(items);
        Assert.Equal(2, items!.Count);
        Assert.Contains(items, i => i.Name == "Item A");
        Assert.Contains(items, i => i.Name == "Item B");
    }
}
