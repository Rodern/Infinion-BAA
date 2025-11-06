using System.Net;
using System.Net.Http.Headers;
using System.Text;
using CampaignsApi.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json;
using Xunit;

namespace CampaignsApi.Tests.Integration;

public class CampaignApiTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly CustomWebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private string? _authToken;

    public CampaignApiTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    private async Task AuthenticateAsync()
    {
        var response = await _client.PostAsync("/api/auth/login", 
            new StringContent(JsonConvert.SerializeObject(new { Username = "test", Password = "test123" }), 
            Encoding.UTF8, "application/json"));

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeAnonymousType(content, new { access_token = "" });
        _authToken = result?.access_token;

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _authToken);
    }

    [Fact]
    public async Task Get_Campaigns_Returns_Unauthorized_Without_Token()
    {
        // Act
        var response = await _client.GetAsync("/api/campaigns");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_Campaigns_Returns_Success_With_Token()
    {
        // Arrange
        await AuthenticateAsync();

        // Act
        var response = await _client.GetAsync("/api/campaigns");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var campaigns = JsonConvert.DeserializeObject<IEnumerable<CampaignDto>>(content);
        Assert.NotNull(campaigns);
    }

    [Fact]
    public async Task Create_Campaign_Returns_Created()
    {
        // Arrange
        await AuthenticateAsync();
        var campaign = new CreateCampaignDto
        {
            Name = "Integration Test Campaign",
            Description = "Created by integration test",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            Budget = 1000m,
            Status = "Draft"
        };

        // Act
        var response = await _client.PostAsync("/api/campaigns",
            new StringContent(JsonConvert.SerializeObject(campaign), Encoding.UTF8, "application/json"));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        
        var content = await response.Content.ReadAsStringAsync();
        var createdCampaign = JsonConvert.DeserializeObject<CampaignDto>(content);
        Assert.NotNull(createdCampaign);
        Assert.Equal(campaign.Name, createdCampaign.Name);
    }

    [Fact]
    public async Task Update_Campaign_Returns_NoContent()
    {
        // Arrange
        await AuthenticateAsync();
        
        // First create a campaign
        var createCampaign = new CreateCampaignDto
        {
            Name = "Campaign To Update",
            Description = "Will be updated",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            Budget = 1000m,
            Status = "Draft"
        };

        var createResponse = await _client.PostAsync("/api/campaigns",
            new StringContent(JsonConvert.SerializeObject(createCampaign), Encoding.UTF8, "application/json"));
        var content = await createResponse.Content.ReadAsStringAsync();
        var campaign = JsonConvert.DeserializeObject<CampaignDto>(content);
        Assert.NotNull(campaign);

        // Update the campaign
        var update = new UpdateCampaignDto
        {
            Name = "Updated Name",
            Status = "Active"
        };

        // Act
        var response = await _client.PutAsync($"/api/campaigns/{campaign.Id}",
            new StringContent(JsonConvert.SerializeObject(update), Encoding.UTF8, "application/json"));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verify the update
        var getResponse = await _client.GetAsync($"/api/campaigns/{campaign.Id}");
        var updatedContent = await getResponse.Content.ReadAsStringAsync();
        var updatedCampaign = JsonConvert.DeserializeObject<CampaignDto>(updatedContent);
        Assert.NotNull(updatedCampaign);
        Assert.Equal(update.Name, updatedCampaign.Name);
        Assert.Equal(update.Status, updatedCampaign.Status);
    }

    [Fact]
    public async Task Delete_Campaign_Returns_NoContent()
    {
        // Arrange
        await AuthenticateAsync();
        
        // First create a campaign
        var createCampaign = new CreateCampaignDto
        {
            Name = "Campaign To Delete",
            Description = "Will be deleted",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            Budget = 1000m,
            Status = "Draft"
        };

        var createResponse = await _client.PostAsync("/api/campaigns",
            new StringContent(JsonConvert.SerializeObject(createCampaign), Encoding.UTF8, "application/json"));
        var content = await createResponse.Content.ReadAsStringAsync();
        var campaign = JsonConvert.DeserializeObject<CampaignDto>(content);
        Assert.NotNull(campaign);

        // Act
        var response = await _client.DeleteAsync($"/api/campaigns/{campaign.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verify the campaign is gone
        var getResponse = await _client.GetAsync($"/api/campaigns/{campaign.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Batch_Create_Campaigns_Returns_Success()
    {
        // Arrange
        await AuthenticateAsync();
        var campaigns = new[]
        {
            new CreateCampaignDto
            {
                Name = "Batch Campaign 1",
                Description = "First batch campaign",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(30),
                Budget = 1000m,
                Status = "Draft"
            },
            new CreateCampaignDto
            {
                Name = "Batch Campaign 2",
                Description = "Second batch campaign",
                StartDate = DateTime.Today.AddDays(1),
                EndDate = DateTime.Today.AddDays(31),
                Budget = 2000m,
                Status = "Draft"
            }
        };

        // Act
        var response = await _client.PostAsync("/api/campaigns/batch",
            new StringContent(JsonConvert.SerializeObject(campaigns), Encoding.UTF8, "application/json"));

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeAnonymousType(content, new { successCount = 0, failureCount = 0, errors = new List<string>() });
        Assert.NotNull(result);
        Assert.Equal(2, result.successCount);
        Assert.Equal(0, result.failureCount);
        Assert.Empty(result.errors);
    }
}