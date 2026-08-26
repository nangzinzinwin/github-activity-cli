using System;
using System.Collections.Generic;
using System.IO;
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
    public void DisplayEvents_IssuesEvent_DisplaysClosedIssue()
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
                    Action = "closed"
                }
            }
        };

        string output = CaptureOutput(() =>
            ActivityFormatter.DisplayEvents(events));

        Assert.Equal(
            "- Closed an issue in owner/repository",
            output.Trim());
    }

    [Fact]
    public void DisplayEvents_IssuesEvent_DisplaysReopenedIssue()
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
                    Action = "reopened"
                }
            }
        };

        string output = CaptureOutput(() =>
            ActivityFormatter.DisplayEvents(events));

        Assert.Equal(
            "- Reopened an issue in owner/repository",
            output.Trim());
    }

    [Fact]
    public void DisplayEvents_IssuesEvent_UnknownAction_DisplaysUpdatedIssue()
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
                    Action = "unknown"
                }
            }
        };

        string output = CaptureOutput(() =>
            ActivityFormatter.DisplayEvents(events));

        Assert.Equal(
            "- Updated an issue in owner/repository",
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
        TextWriter originalOutput = Console.Out;

        using StringWriter output = new StringWriter();

        Console.SetOut(output);

        try
        {
            action();
            return output.ToString();
        }
        finally
        {
            Console.SetOut(originalOutput);
        }
    }
}
