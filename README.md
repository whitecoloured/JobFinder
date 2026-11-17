# JobFinder

JobFinder is a .NET worker service that collects recent software developer vacancies from job boards and sends new listings to a Telegram chat. PostgreSQL stores job keys so previously sent listings can be skipped on later runs.

## Current sources

The application currently registers these sources:

- NoFluffJobs
- JustJoinIT
- LinkedIn

Pracuj.pl has an implementation in the repository, but it is not currently enabled in `Program.cs`. Search terms and location filters are currently defined in each source implementation; they target .NET roles around Warsaw.

Job board endpoints and page markup can change, which may require updates to the source parsers.

## Requirements

For the Docker setup:

- Docker Engine or Docker Desktop with the Compose plugin
- A Telegram bot token and the target chat ID

For running outside Docker:

- .NET 10 SDK
- PostgreSQL
- The same Telegram credentials

## Run with Docker Compose

Create a `.env` file in the repository root. This file is ignored by Git.

```dotenv
POSTGRES_DB=jobfinder
POSTGRES_USER=jobfinder
POSTGRES_PASSWORD=replace-with-a-strong-password
TELEGRAM_BOT_TOKEN=your-telegram-bot-token
TELEGRAM_CHAT_ID=your-target-chat-id
```

Start the database and worker:

```bash
docker compose up --build -d
```

The application waits for PostgreSQL's health check, applies pending EF Core migrations at startup, then begins fetching jobs. It runs once at startup and repeats approximately every hour.

View application logs:

```bash
docker compose logs -f app
```

Stop the services while preserving the database volume:

```bash
docker compose down
```

To also delete the stored database data, run `docker compose down -v`.

## Run locally

Start a PostgreSQL instance, then provide the configuration values through environment variables. In PowerShell:

```powershell
$env:ConnectionStrings__JobFinderDB = "Host=localhost;Port=5432;Database=jobfinder;Username=jobfinder;Password=your-password"
$env:TelegramBot__BotToken = "your-telegram-bot-token"
$env:TelegramBot__ChatId = "your-target-chat-id"
dotnet run
```

The application applies migrations on startup. Stop it with `Ctrl+C`.

## Configuration

Configuration uses the standard .NET configuration provider. Environment variables override values from `appsettings.json`; use double underscores (`__`) for nested settings.

| Setting | Purpose |
| --- | --- |
| `ConnectionStrings__JobFinderDB` | PostgreSQL connection string |
| `TelegramBot__BotToken` | Telegram bot token |
| `TelegramBot__ChatId` | Chat or channel ID where messages are sent |
| `TelegramBot__TemplateMessage` | Optional Telegram HTML message template |

The default template is defined in `appsettings.json`. It supports `{title}`, `{company}`, `{location}`, `{seniority}`, `{salary}`, `{skills}`, `{source}`, `{posted}`, and `{url}` placeholders. Telegram messages are sent using HTML parse mode.

Keep credentials in `.env`, environment variables, or .NET User Secrets. Do not commit real tokens or passwords.

## How it works

1. `Worker` creates a dependency injection scope and invokes the job-finding service.
2. Registered job sources fetch and map listings concurrently.
3. The service compares each listing's URL and source with keys stored in PostgreSQL.
4. New listings are sent to Telegram, then their keys are saved.
5. The worker waits about one hour before the next run.

The database contains deduplication keys rather than complete job listings. EF Core migrations are in `Migrations/` and are applied automatically when the application starts.

## Project layout

- `Sources/` — job board clients and response models
- `Clients/` — HTTP fetching and Telegram notification
- `Services/` — orchestration and deduplication
- `Data/` and `Migrations/` — PostgreSQL context, mapping, and schema migrations
- `Models/` — normalized job listing and deduplication key models
