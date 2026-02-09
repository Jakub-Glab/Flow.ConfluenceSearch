using Flow.ConfluenceSearch.Auth;
using Flow.ConfluenceSearch.ConfluenceClient;
using Shouldly;

namespace Flow.ConfluenceSearch.Test;

public class ConfluenceSearchClientIntegrationTests
{
    [Fact]
    public async Task SearchCqlAsync_LiveConfluence_ReturnsResponse_WhenEnabled()
    {
        if (!IsIntegrationEnabled())
            return;

        var baseUrl = GetRequiredEnv("CONFLUENCE_BASE_URL");
        var email = GetRequiredEnv("CONFLUENCE_EMAIL");
        var token = GetRequiredEnv("CONFLUENCE_API_TOKEN");

        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri(EnsureTrailingSlash(baseUrl)),
            Timeout = TimeSpan.FromSeconds(30),
        };

        var authHeader = AuthorizationHeaderBuilder.Build(email, token);
        authHeader.ShouldNotBeNull();
        httpClient.DefaultRequestHeaders.Authorization = authHeader;
        httpClient.DefaultRequestHeaders.Accept.ParseAdd("application/json");

        var sut = new ConfluenceSearchClient(() => httpClient);
        var result = await sut.SearchCqlAsync(
            "contributor = currentUser() order by lastmodified desc",
            10,
            CancellationToken.None
        );

        result.ShouldNotBeNull();
        result.Results.ShouldNotBeNull();
    }

    private static bool IsIntegrationEnabled() =>
        string.Equals(
            Environment.GetEnvironmentVariable("RUN_CONFLUENCE_INTEGRATION_TESTS"),
            "1",
            StringComparison.Ordinal
        );

    private static string GetRequiredEnv(string envName)
    {
        var value = Environment.GetEnvironmentVariable(envName);
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException(
                $"Environment variable '{envName}' is required when RUN_CONFLUENCE_INTEGRATION_TESTS=1."
            );

        return value;
    }

    private static string EnsureTrailingSlash(string baseUrl) =>
        baseUrl.EndsWith("/", StringComparison.Ordinal) ? baseUrl : $"{baseUrl}/";
}
