using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MercurySchoolWebTest.Endpoints;

/// <summary>
/// Verifies resource tags in the generated OpenAPI document.
/// </summary>
/// <remarks>Provides integration tests for the Swagger document's account and person endpoint tags.</remarks>
/// <param name="factory">Creates the test server and HTTP clients used by the tests.</param>
public class OpenApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
	private readonly WebApplicationFactory<Program> _factory = factory;

	[Theory]
	[InlineData("/api/account", "get", "Accounts")]
	[InlineData("/api/account/{id}", "get", "Accounts")]
	[InlineData("/api/account/{id}", "patch", "Accounts")]
	[InlineData("/api/account", "post", "Accounts")]
	[InlineData("/api/person", "get", "People")]
	[InlineData("/api/person", "post", "People")]
	[InlineData("/api/person/{id}", "get", "People")]
	public async Task SwaggerDocument_UsesResourceTags(string path, string method, string expectedTag)
	{
		using var client = _factory.CreateClient();

		var response = await client.GetAsync("/swagger/v1/swagger.json");
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);

		using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
		var actualTag = document.RootElement
			.GetProperty("paths")
			.GetProperty(path)
			.GetProperty(method)
			.GetProperty("tags")[0]
			.GetString();

		Assert.Equal(expectedTag, actualTag);
	}
}
