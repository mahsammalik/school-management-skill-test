using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DotNET_service.Models;
using DotNET_service.Options;
using Microsoft.Extensions.Options;

namespace DotNET_service.Services;

public sealed class StudentApiClient : IStudentApiClient
{
    private readonly HttpClient _httpClient;
    private readonly BackendApiOptions _options;
    private readonly JsonSerializerOptions _jsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public StudentApiClient(HttpClient httpClient, IOptions<BackendApiOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<StudentDetail?> GetStudentByIdAsync(int id, CancellationToken cancellationToken)
    {
        await EnsureAuthenticatedAsync(cancellationToken);

        var request = new HttpRequestMessage(HttpMethod.Get, $"students/{id}");
        var csrfToken = _httpClient.DefaultRequestHeaders.Contains("x-csrf-token")
            ? _httpClient.DefaultRequestHeaders.GetValues("x-csrf-token").FirstOrDefault()
            : null;

        if (!string.IsNullOrWhiteSpace(csrfToken))
        {
            request.Headers.TryAddWithoutValidation("x-csrf-token", csrfToken);
        }

        var response = await _httpClient.SendAsync(request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        await using var bodyStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonSerializer.DeserializeAsync<StudentDetail>(
            bodyStream,
            _jsonSerializerOptions,
            cancellationToken
        );
    }

    private async Task EnsureAuthenticatedAsync(CancellationToken cancellationToken)
    {
        if (_httpClient.DefaultRequestHeaders.Contains("x-csrf-token"))
        {
            return;
        }

        var loginPayload = new
        {
            username = _options.Username,
            password = _options.Password
        };

        var response = await _httpClient.PostAsJsonAsync(_options.LoginEndpoint, loginPayload, cancellationToken);
        response.EnsureSuccessStatusCode();

        if (!response.Headers.TryGetValues("Set-Cookie", out var setCookieValues))
        {
            throw new InvalidOperationException("Backend authentication cookies were not returned.");
        }

        var cookies = setCookieValues
            .Select(ParseCookiePair)
            .Where(pair => !string.IsNullOrWhiteSpace(pair.Name) && !string.IsNullOrWhiteSpace(pair.Value))
            .GroupBy(pair => pair.Name, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.Last())
            .ToArray();

        var csrfCookie = cookies.FirstOrDefault(pair => pair.Name.Equals("csrfToken", StringComparison.OrdinalIgnoreCase));

        if (string.IsNullOrWhiteSpace(csrfCookie.Value))
        {
            throw new InvalidOperationException("CSRF token cookie was not returned.");
        }

        _httpClient.DefaultRequestHeaders.Remove("x-csrf-token");
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("x-csrf-token", csrfCookie.Value);
        _httpClient.DefaultRequestHeaders.Remove("Cookie");
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation(
            "Cookie",
            string.Join("; ", cookies.Select(cookie => $"{cookie.Name}={cookie.Value}"))
        );
    }

    private static (string Name, string Value) ParseCookiePair(string setCookieHeader)
    {
        var firstSegment = setCookieHeader.Split(';', 2)[0];
        var parts = firstSegment.Split('=', 2);
        if (parts.Length != 2)
        {
            return (string.Empty, string.Empty);
        }

        return (parts[0].Trim(), parts[1].Trim());
    }
}
