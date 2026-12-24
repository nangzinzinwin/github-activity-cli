# github-activity-cli

[![.NET](https://github.com/nangzinzinwin/github-activity-cli/actions/workflows/dotnet.yml/badge.svg)](https://github.com/nangzinzinwin/github-activity-cli/actions/workflows/dotnet.yml)

A command-line interface (CLI) tool built in C# (.NET 8) that fetches and formats a GitHub user's public activity events from the GitHub REST API.

## Features

- Fetches public events from `https://api.github.com/users/{username}/events` via `GitHubClient` (implements `IDisposable`, URL-encodes usernames, and handles `404` and `403`/`429` rate limits)
- Formats event output via `ActivityFormatter` (`PushEvent`, `IssuesEvent` actions, `WatchEvent`, empty state, and fallback formatting)
- Supports `--help` / `-h` usage output and non-zero exit codes on HTTP, timeout, JSON, and unexpected errors
- Includes xUnit unit tests in `Tests/GithubActivityCLI.Tests.csproj` and GitHub Actions CI in `.github/workflows/dotnet.yml`

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Usage

```bash
# Fetch activity for the default username (nangzinzinwin)
dotnet run --

# Fetch activity for a specific GitHub user
dotnet run -- octocat

# Show usage help
dotnet run -- --help
``` 

## Running Tests

```bash
dotnet test Tests/GithubActivityCLI.Tests.csproj
```

## Project Structure

- `Program.cs` — CLI entry point, argument parsing, error handling, and exit codes
- `GitHubClient.cs` — GitHub REST API client and event DTOs
- `ActivityFormatter.cs` — Console output formatting for GitHub events
- `GithubActivityCLI.csproj` — Console app (`net8.0`, nullable enabled, warnings as errors)
- `Tests/` — xUnit test project (`ActivityFormatterTests.cs`)
- `.github/workflows/dotnet.yml` — CI build and test workflow
  
