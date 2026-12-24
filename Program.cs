using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

public class Program
{
    private const string DefaultUsername = "nangzinzinwin";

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

            using var client = new GitHubClient();
            var events = await client.GetUserEventsAsync(username);

            Console.WriteLine("Data fetched successfully!");
            ActivityFormatter.DisplayEvents(events);
            return 0;
        }
        catch (HttpRequestException ex)
        {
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

    private static bool HasHelpFlag(string[]? args) =>
        args is { Length: > 0 } && (args[0] == "--help" || args[0] == "-h");

    private static void PrintUsage()
    {
        Console.WriteLine("Usage: github-activity-cli [username]");
        Console.WriteLine($"Default username: {DefaultUsername}");
    }

    private static string GetUsername(string[]? args)
    {
        if (args is { Length: > 0 } && !string.IsNullOrWhiteSpace(args[0]))
        {
            return args[0].Trim();
        }

        return DefaultUsername;
    }
}
