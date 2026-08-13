using System;
using System.Collections.Generic;
using Xunit;

public class ActivityFormatterTests
{
    [Fact]
    public void DisplayEvents_EmptyList_DisplaysNoActivityMessage()
    {
        var events = new List<GitHubEvent>();

        string output = CaptureOutput(() =>
            ActivityFormatter.DisplayEvents(events));

        Assert.Equal("No public activity found.", output.Trim());
    }

    [Fact]
    public void DisplayEvents_PushEvent_DisplaysCommitCountAndRepository()
    {
        var events = new List<GitHubEvent>
        {
            new GitHubEvent
            {
                Type = "PushEvent",
                Repo = new GitHubRepository
                {
                    Name = "torvalds/linux"
                },
                Payload = new GitHubEventPayload
                {
                    Commits = new List<GitHubCommit>
                    {
                        new GitHubCommit { Sha = "abc123" },
                        new GitHubCommit { Sha = "def456" }
                    }
                }
            }
        };

        string output = CaptureOutput(() =>
            ActivityFormatter.DisplayEvents(events));

        Assert.Equal(
            "- Pushed 2 commit(s) to torvalds/linux",
            output.Trim());
    }

    [Fact]
    public void DisplayEvents_IssuesEvent_DisplaysOpenedIssue()
    {
        var events = new List<GitHubEvent>
        {
            new GitHubEvent
            {
                Type = "IssuesEvent",
                Repo = new GitHubRepository
                {
                    Name = "owner/repository"
                },
                Payload = new GitHubEventPayload
                {
                    Action = "opened"
                }
            }
        };

        string output = CaptureOutput(() =>
            ActivityFormatter.DisplayEvents(events));

        Assert.Equal(
            "- Opened an issue in owner/repository",
            output.Trim());
    }

    [Fact]
    public void DisplayEvents_WatchEvent_DisplaysStarredRepository()
    {
        var events = new List<GitHubEvent>
        {
            new GitHubEvent
            {
                Type = "WatchEvent",
                Repo = new GitHubRepository
                {
                    Name = "owner/repository"
                }
            }
        };

        string output = CaptureOutput(() =>
            ActivityFormatter.DisplayEvents(events));

        Assert.Equal(
            "- Starred owner/repository",
            output.Trim());
    }

    [Fact]
    public void DisplayEvents_UnknownEvent_DisplaysEventType()
    {
        var events = new List<GitHubEvent>
        {
            new GitHubEvent
            {
                Type = "ForkEvent",
                Repo = new GitHubRepository
                {
                    Name = "owner/repository"
                }
            }
        };

        string output = CaptureOutput(() =>
            ActivityFormatter.DisplayEvents(events));

        Assert.Equal(
            "- Performed ForkEvent on owner/repository",
            output.Trim());
    }

    private static string CaptureOutput(Action action)
    {
        var originalOutput = Console.Out;

        using var writer = new System.IO.StringWriter();

        Console.SetOut(writer);

        try
        {
            action();
            return writer.ToString();
        }
        finally
        {
            Console.SetOut(originalOutput);
        }
    }
}
