using System;
using System.Collections.Generic;

// Formats GitHub events and displays them in a user-friendly format.
public class ActivityFormatter
{
    public static void DisplayEvents(List<GitHubEvent> events)
    {
        if (events == null || events.Count == 0)
        {
            Console.WriteLine("No public activity found.");
            return;
        }

        foreach (GitHubEvent githubEvent in events)
        {
            string eventType = githubEvent.Type ?? "UnknownEvent";
            string repoName = githubEvent.Repo?.Name ?? "Unknown repository";

            switch (eventType)
            {
                case "PushEvent":
                    int commitCount = githubEvent.Payload?.Commits?.Count ?? 0;
                    Console.WriteLine(
                        $"- Pushed {commitCount} commit(s) to {repoName}");
                    break;

                case "IssuesEvent":
                    string issueAction = githubEvent.Payload?.Action ?? "updated";
                    Console.WriteLine(
                        $"- {FormatAction(issueAction)} an issue in {repoName}");
                    break;

                case "WatchEvent":
                    Console.WriteLine($"- Starred {repoName}");
                    break;

                default:
                    Console.WriteLine(
                        $"- Performed {eventType} on {repoName}");
                    break;
            }
        }
    }

    // Converts GitHub issue actions into user-friendly display text.
    private static string FormatAction(string action)
    {
        return action switch
        {
            "opened" => "Opened",
            "closed" => "Closed",
            "reopened" => "Reopened",
            _ => "Updated"
        };
    }
}
