# MyMovieLibrary

Full-stack personal media catalog, metadata crawler, and library management application built with **.NET 9**, **Microsoft SQL Server 2019+**, and **Angular 20 / Ionic** (`Angular/MyMovieLibrary-Web`).

## Architecture & Repository Structure

* `DotNet/MyMovieLibrary.Net.sln` — Backend solution:

  * `MyMovieLibrary.Api` — REST endpoints, JWT authentication, and SignalR real-time hubs (`MediaQueueHub`, `TranslationHub`).

  * `MyMovieLibrary.Business` — Core domain logic, EF Core contexts (`CoreContext`, `BeyondContext`, `SystemContext`), background queue/worker (`QueueManager`, `QueueWorker`), Azure Blob Storage integration, and translation services (`GeminiTranslationService`).

  * `MyMovieLibrary.Common` — Shared DTOs, enums, interfaces, and helpers.

  * `MyMovieLibrary.Tmdb` — TMDB API client (`APICore`, HTTP layer, DTOs, and utilities).

  * `MyMovieLibrary.KeepAlive` — Keep-alive background function project.

* `Angular/MyMovieLibrary-Web` — Frontend web/mobile client built with **Angular 20** and **Ionic** (including i18n assets under `src/assets/i18n/` and environment configs under `src/environments/`).

* `DBs/` — Database creation/schema scripts (`.sql`) and backup files (`.bak`) for `MyMovieLibrary`, `MyMovieLibrary.Beyond`, and `MyMovieLibrary.System`.

## Prerequisites

1. **Microsoft SQL Server 2019 or later** (minimum supported version) and SQL Server Management Studio (SSMS) or `sqlcmd`.

2. **.NET 9 SDK** and an IDE such as Visual Studio 2022+, VS Code, or Cursor.

3. **Node.js & Angular CLI (Angular 20)** — Required for building and running the frontend client in `Angular/MyMovieLibrary-Web`.

4. **TMDB Developer Account & API Key** — Register at [The Movie Database (TMDB)](https://www.themoviedb.org/) to obtain an API key for movie, TV series, cast/crew, and image metadata lookups.

5. **Azure Storage Account (Blob Storage)** — Provision an Azure Storage account and blob container for storing/serving media assets (`AzureBlobStorageService`).

6. **Gemini API Key** (if using AI translation features via `GeminiTranslationService`).

## Setup & Configuration

### 1. Database Creation (SQL Server 2019+)

Create or restore the required databases (`MyMovieLibrary`, `MyMovieLibrary.Beyond`, and `MyMovieLibrary.System`) using the scripts and `.bak` files located in the `DBs/` folder.

### 2. Backend Configuration (`.NET 9`)

1. Open `DotNet/MyMovieLibrary.Net.sln`.

2. Update `DotNet/MyMovieLibrary.Api/appsettings.json` and `DotNet/MyMovieLibrary.Api/appsettings.Development.json` (or use .NET User Secrets / environment variables) with your local values:

   * SQL Server 2019+ connection strings

   * Azure Blob Storage connection string / container settings

   * TMDB API key

   * Gemini API key (if applicable)

   * JWT signing key and Hashids salt

3. Check `DotNet/MyMovieLibrary.Api/Properties/launchSettings.json` for local launch profiles and ports:

   * `http`: `http://0.0.0.0:5000` (Swagger enabled in `Development`)

   * `https`: `https://localhost:7164;http://localhost:5058`

   * `IIS Express`: `http://localhost:59927/` (SSL port `44333`)

### 3. Frontend Configuration (Angular 20 / Ionic)

1. Navigate to `Angular/MyMovieLibrary-Web` and install dependencies:

   ```bash
   npm install
   ```

2. Verify the API base URL, SignalR hub endpoints, and proxy settings in `src/environments/environment.ts`, `src/environments/environment.prod.ts`, and `src/proxy.conf.json` so they point to the running backend URL configured in `launchSettings.json` (for example, `https://localhost:7164` or `http://localhost:5058`).

3. Start the frontend development server:

   ```bash
   npm run start
   ```

## Notes

* Sensitive keys, connection strings, and tokens have been replaced with placeholders prior to publication; never commit real credentials or secret files to version control.