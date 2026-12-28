# SOC Task Manager

[![CI](https://github.com/yahyo-mehron/SocTaskManager/actions/workflows/ci.yml/badge.svg)](https://github.com/yahyo-mehron/SocTaskManager/actions/workflows/ci.yml)
![.NET](https://img.shields.io/badge/.NET-10.0-purple)
![Language](https://img.shields.io/badge/Language-C%23-blue)
![Tests](https://img.shields.io/badge/Tests-17%20passed-brightgreen)


A C# console application for practicing incident triage in a security operations center (SOC) lab. Record an alert manually, classify it, update its status by ID and review the open workload after a restart.

The app runs locally with .NET 10. The console prompts are in Russian. It uses a single JSON file and requires no database server or SIEM connection.

## Quick start

Install the .NET 10 SDK and Git, then run these commands in a terminal.

```sh
git clone https://github.com/yahyo-mehron/SocTaskManager.git
cd SocTaskManager
dotnet build -c Release
dotnet run -c Release --no-build
```

If you already have the source, run the last two commands from the directory containing `SocTaskManager.csproj`.

## Try a sample incident

Choose `1` to add an incident. This fictional example represents an alert that an analyst has already reviewed and classified. The app does not detect attacks automatically.

| Prompt | Example input | Meaning |
| --- | --- | --- |
| Title | `Failed RDP sign-ins` | Short summary |
| Description | `Five failures in two minutes` | Observed activity |
| Priority | `высокий` | High handling priority |
| Due date | Press Enter | No deadline |
| Category | `3` | BruteForce |
| Severity | `4` | Critical |
| Source IP | `192.0.2.15` | Example address |
| Hostname, if prompted | `lab-ws-01` | Example workstation |

Priority accepts `низкий` (low), `средний` (medium) or `высокий` (high). Dates use `dd.MM.yyyy`. Priority describes how soon to act. Severity describes the assessed impact.

1. Choose `2` to list incidents and note the new ID. The displayed status should be `New`.
2. Choose `4`, enter the ID, then select `2` for `Investigating`.
3. Choose `4` again, enter the same ID and select `3` for `Resolved`.
4. Exit with `0`. Run `dotnet run -c Release --no-build` again in the same directory.
5. Choose `2` to verify the saved status, then `3` to view the report.

With only this sample in the file, the report should show **1 total, 1 high priority, 1 completed, 0 open and 0 overdue**. To reopen the record, change its status back to `Investigating`.

## How the report counts incidents

| Status selection | Report group |
| --- | --- |
| `1` New or `2` Investigating | Open |
| `3` Resolved or `4` FalsePositive | Completed |

An open incident is overdue only when its assigned due date is earlier than today. Incidents due today and incidents without deadlines stay out of the overdue count.

## Project structure

| Source | Responsibility |
| --- | --- |
| [Program.cs](Program.cs) | Runs the menu, assigns IDs and coordinates status changes |
| [Models](Models/) | Defines the incident record, categories, severities and statuses |
| [InputModule](Modules/InputModule.cs) | Reads console input and validates priority, date, menu choices and source IP |
| [StorageModule](Modules/StorageModule.cs) | Loads and saves records with System.Text.Json |
| [ReportModule](Modules/ReportModule.cs) | Implements IReportModule and calculates report totals |

## Local data

Use synthetic lab data. The app stores records in plain text in `tasks.json` in the working directory. Keep that file and `tasks.json.tmp` out of Git. Run one instance at a time to avoid overwriting changes.

If the app reports unreadable JSON, make a backup before repairing the file. Verify that the existing records load before adding new ones.

See the [roadmap](ROADMAP.md) for input checks, automated tests and planned lab integrations.
