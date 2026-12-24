using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

// Entry point for the GitHub Activity CLI application.
public class Program
{
    // Default account checked when no username argument is provided.
    private const string DefaultUsername = "nangzinzinwin";

    // Runs the CLI and returns a process exit code (0 for success, 1 for failure).
    public static async Task<int> Main(string[] args)
    {
        if (HasHelpFlag(args))
        {
            PrintUsage();
            return 0;
        }

        string username = GetUsername(args);

        try
        {
            Console.WriteLine($"Fetching activity for {username}...");

            // Dispose the client once the request completes to release HTTP resources.
            using var client = new GitHubClient();
            var events = await client.GetUserEventsAsync(username);

            Console.WriteLine("Data fetched successfully!");
            ActivityFormatter.DisplayEvents(events);
            return 0;
        }
        catch (HttpRequestException ex)
        {
            // Covers missing users, rate limits, and non-success HTTP responses.
            Console.Error.WriteLine($"Network/API error: {ex.Message}");
            return 1;
        }
        catch (TaskCanceledException)
        {
            Console.Error.WriteLine("Request timed out while contacting GitHub.");
            return 1;
        }
        catch (JsonException ex)
        {
            Console.Error.WriteLine($"Failed to parse GitHub response: {ex.Message}");
            return 1;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
            return 1;
        }
    }

    // Checks whether the user requested CLI usage help.
    private static bool HasHelpFlag(string[]? args) =>
        args is { Length: > 0 } && (args[0] == "--help" || args[0] == "-h");

    // Prints command usage and the configured default username.
    private static void PrintUsage()
    {
        Console.WriteLine("Usage: github-activity-cli [username]");
        Console.WriteLine($"Default username: {DefaultUsername}");
    }

    // Resolves the target GitHub username from CLI arguments or falls back to default.
    private static string GetUsername(string[]? args)
    {
        if (args is { Length: > 0 } && !string.IsNullOrWhiteSpace(args[0]))
        {
            return args[0].Trim();
        }

        return DefaultUsername;
    }
}
