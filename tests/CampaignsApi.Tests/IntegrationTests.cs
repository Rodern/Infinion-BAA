using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CampaignsApi.Tests
{
    public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public IntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetCampaigns_Requires_Authorization()
        {
            var client = _factory.CreateClient();

            var resp = await client.GetAsync("/api/campaigns");

            Assert.Equal(System.Net.HttpStatusCode.Unauthorized, resp.StatusCode);
        }

        [Fact]
        public async Task Can_Get_Jwt_And_Access_Protected_Endpoint()
        {
            var client = _factory.CreateClient();

            var tokenReq = new { username = "tester", password = "p@ssw0rd" };
            var content = new StringContent(JsonSerializer.Serialize(tokenReq), Encoding.UTF8, "application/json");
            var tokenResp = await client.PostAsync("/api/auth/token", content);
            tokenResp.EnsureSuccessStatusCode();

            var tokenJson = await tokenResp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(tokenJson);
            var token = doc.RootElement.GetProperty("access_token").GetString();

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var resp = await client.GetAsync("/api/campaigns");
            Assert.Equal(System.Net.HttpStatusCode.OK, resp.StatusCode);
        }
    }
}
