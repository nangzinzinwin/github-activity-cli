using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

// Handles communication with the GitHub API.
public class GitHubClient
{
    private const string GitHubApiUrl = "https://api.github.com/users/{0}/events";

    private readonly HttpClient _httpClient;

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
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Username cannot be empty.");
        }

        string url = string.Format(GitHubApiUrl, username);

        using HttpResponseMessage response = await _httpClient.GetAsync(
            url,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new HttpRequestException(
                "User not found. Please check the username.");
        }

        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();

        // Converts the JSON response into strongly typed GitHub event objects.
        List<GitHubEvent> events =
            JsonSerializer.Deserialize<List<GitHubEvent>>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                })
            ?? new List<GitHubEvent>();

        return events;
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
