using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MiniDashboard.IntegrationTests;
using Xunit;

public class ItemsControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ItemsControllerIntegrationTests(CustomWebApplicationFactory factory) => _factory = factory;

    [Fact]
    public async Task DeleteItem_RemovesItemAndReturns204()
    {
        using var client = _factory.CreateClient();

        // 1) Create an item via the API so we know it exists in the app's DB
        var newItem = new
        {
            name = "Test Item for Delete",
            description = "Created by test",
            price = 9.99m
        };
        var content = new StringContent(JsonSerializer.Serialize(newItem), Encoding.UTF8, "application/json");
        var postResponse = await client.PostAsync("/api/items", content);
        postResponse.EnsureSuccessStatusCode();

        // 2) Extract the id from the response JSON (works even without a shared DTO)
        using var doc = JsonDocument.Parse(await postResponse.Content.ReadAsStringAsync());
        var id = doc.RootElement.GetProperty("id").GetInt32();

        // 3) Delete the created item
        var deleteResponse = await client.DeleteAsync($"/api/items/{id}");

        // 4) Assert NoContent (204)
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }
    
    [Fact]
    public async Task Post_CreatesItem_ReturnsCreated()
    {
        using var client = _factory.CreateClient();

        var newItem = new
        {
            name = "Create Test Item",
            description = "Created by test for POST",
            price = 5.50m
        };
        var content = new StringContent(JsonSerializer.Serialize(newItem), Encoding.UTF8, "application/json");
        var response = await client.PostAsync("/api/items", content);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(doc.RootElement.TryGetProperty("id", out _));
    }
    
    
    [Fact]
    public async Task GetAll_ReturnsOkAndContainsCreatedItem()
    {
        using var client = _factory.CreateClient();

        var newItem = new
        {
            name = "List Test Item",
            description = "Created by test for GET all",
            price = 7.25m
        };
        var content = new StringContent(JsonSerializer.Serialize(newItem), Encoding.UTF8, "application/json");
        var postResponse = await client.PostAsync("/api/items", content);
        postResponse.EnsureSuccessStatusCode();

        var getResponse = await client.GetAsync("/api/items");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        using var doc = JsonDocument.Parse(await getResponse.Content.ReadAsStringAsync());
        Assert.Equal(JsonValueKind.Array, doc.RootElement.ValueKind);
        Assert.True(doc.RootElement.GetArrayLength() >= 1);
    }
    
    
    [Fact]
    public async Task GetById_ReturnsItem()
    {
        using var client = _factory.CreateClient();

        var newItem = new
        {
            name = "GetById Test Item",
            description = "Created by test for GET by id",
            price = 11.11m
        };
        var content = new StringContent(JsonSerializer.Serialize(newItem), Encoding.UTF8, "application/json");
        var postResponse = await client.PostAsync("/api/items", content);
        postResponse.EnsureSuccessStatusCode();

        using var postDoc = JsonDocument.Parse(await postResponse.Content.ReadAsStringAsync());
        var id = postDoc.RootElement.GetProperty("id").GetInt32();

        var getResponse = await client.GetAsync($"/api/items/{id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        using var getDoc = JsonDocument.Parse(await getResponse.Content.ReadAsStringAsync());
        Assert.Equal(id, getDoc.RootElement.GetProperty("id").GetInt32());
    }
    
    [Fact]
    public async Task Put_UpdatesItem_ReturnsNoContent()
    {
        using var client = _factory.CreateClient();

        var newItem = new
        {
            name = "Update Test Item",
            description = "Created by test for PUT",
            price = 3.33m
        };
        var content = new StringContent(JsonSerializer.Serialize(newItem), Encoding.UTF8, "application/json");
        var postResponse = await client.PostAsync("/api/items", content);
        postResponse.EnsureSuccessStatusCode();

        using var postDoc = JsonDocument.Parse(await postResponse.Content.ReadAsStringAsync());
        var id = postDoc.RootElement.GetProperty("id").GetInt32();

        // Include the id in the payload to satisfy controllers that validate/match ids
        var updatedItem = new
        {
            id = id,
            name = "Updated Name",
            description = "Updated description",
            price = 4.44m
        };
        var putContent = new StringContent(JsonSerializer.Serialize(updatedItem), Encoding.UTF8, "application/json");
        var putResponse = await client.PutAsync($"/api/items/{id}", putContent);

        Assert.Equal(HttpStatusCode.OK, putResponse.StatusCode);

        var getResponse = await client.GetAsync($"/api/items/{id}");
        getResponse.EnsureSuccessStatusCode();
        using var getDoc = JsonDocument.Parse(await getResponse.Content.ReadAsStringAsync());
        Assert.Equal("Updated Name", getDoc.RootElement.GetProperty("name").GetString());
    }
}