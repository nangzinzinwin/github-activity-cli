using System;
using System.Threading.Tasks;

class Program
{
    private const string DefaultUsername = "torvalds";

    static async Task Main(string[] args)
    {
        string username = GetUsername(args);

        GitHubClient client = new GitHubClient();

        try
        {
            Console.WriteLine($"Fetching activity for {username}...");

            var events = await client.GetUserEventsAsync(username);

            Console.WriteLine("Data fetched successfully!");

            ActivityFormatter.DisplayEvents(events);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static string GetUsername(string[] args)
    {
        if (args != null && args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
        {
            return args[0].Trim();
        }

        return DefaultUsername;
    }
}
