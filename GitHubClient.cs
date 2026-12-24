using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

// Handles communication with the GitHub REST API.
public sealed class GitHubClient : IDisposable
{
    private const string GitHubApiUrlTemplate = "https://api.github.com/users/{0}/events";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private bool _disposed;

    public GitHubClient()
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        _httpClient.DefaultRequestHeaders.Add("User-Agent", "GithubActivityCLI");
    }

    // Retrieves a user's public GitHub events from the API.
    public async Task<List<GitHubEvent>> GetUserEventsAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Username cannot be empty.", nameof(username));
        }

        string trimmedUsername = username.Trim();
        string encodedUsername = Uri.EscapeDataString(trimmedUsername);
        string url = string.Format(GitHubApiUrlTemplate, encodedUsername);

        using HttpResponseMessage response = await _httpClient.GetAsync(url, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new HttpRequestException($"User '{trimmedUsername}' not found on GitHub.");
        }

        if (response.StatusCode == HttpStatusCode.Forbidden ||
            response.StatusCode == HttpStatusCode.TooManyRequests)
        {
            throw new HttpRequestException(
                "GitHub API rate limit exceeded. Try again later or use an authenticated request.");
        }

        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync(cancellationToken);

        return JsonSerializer.Deserialize<List<GitHubEvent>>(json, SerializerOptions)
            ?? new List<GitHubEvent>();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _httpClient.Dispose();
        _disposed = true;
    }
}

// Represents a GitHub event returned by the API.
public class GitHubEvent
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("repo")]
    public GitHubRepository? Repo { get; set; }

    [JsonPropertyName("payload")]
    public GitHubEventPayload? Payload { get; set; }
}

// Represents repository information from a GitHub event.
public class GitHubRepository
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }
}

// Represents event-specific information from the GitHub API.
public class GitHubEventPayload
{
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    [JsonPropertyName("commits")]
    public List<GitHubCommit>? Commits { get; set; }
}

// Represents a commit included in a GitHub push event.
public class GitHubCommit
{
    [JsonPropertyName("sha")]
    public string? Sha { get; set; }
}

