# RoyConsult SalesAgent 🚀

Welcome to the **RoyConsult Automated Sales Agent**! This project is a fully self-hosted lead generation, processing, and outbound campaign suite built with C# and .NET 10. 

It acts as an autonomous pipeline that scrapes business registries, uses Gemini AI to suggest professional domain names, generates high-quality website mockups dynamically using Playwright, and sends compelling email pitches using FluentEmail.

## 🌟 Features

- 🕵️ **The Scout**: A background worker that intelligently scrapes public registries to find newly registered businesses that lack an online presence.
- 🧠 **AI Enrichment**: Integrates with Google's Gemini AI to analyze business names and propose catchy, available domains.
- 🎨 **The Designer**: Utilizes Microsoft Playwright to inject dynamic data into a premium HTML template and capture high-resolution website mockups.
- ✉️ **The Closer**: Sends automated, visually distinct HTML email pitches with embedded mockups using FluentEmail.
- 📊 **Real-time Dashboard**: A sleek Blazor Server dashboard providing pipeline metrics, automated revenue forecasts, and a comprehensive Leads Pipeline table.

## 🏗️ Architecture

The solution is divided into modular projects:
- `RoyConsult.SalesAgent.Core`: Shared domain models and Entity Framework Core DbContext (PostgreSQL).
- `RoyConsult.SalesAgent.Scout`: The background worker service for scraping and AI enrichment.
- `RoyConsult.SalesAgent.Designer`: The Playwright mockup generator.
- `RoyConsult.SalesAgent.Dashboard`: The Blazor Web App user interface and email sender.
- `RoyConsult.SalesAgent.Tests`: xUnit testing framework to ensure reliability.

## 🚀 Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL](https://www.postgresql.org/download/)
- A Gemini API Key

### Configuration
1. Clone the repository.
2. Ensure your PostgreSQL database is running.
3. Apply Entity Framework migrations to create the database:
   ```bash
   dotnet ef database update --project RoyConsult.SalesAgent.Core/RoyConsult.SalesAgent.Core.csproj --startup-project RoyConsult.SalesAgent.Dashboard/RoyConsult.SalesAgent.Dashboard.csproj
   ```
4. Set your Gemini API Key using .NET Secret Manager in the Scout project:
   ```bash
   dotnet user-secrets set "Gemini:ApiKey" "YOUR_API_KEY" --project RoyConsult.SalesAgent.Scout/RoyConsult.SalesAgent.Scout.csproj
   ```
5. Install Playwright browsers:
   ```bash
   pwsh bin/Debug/net10.0/playwright.ps1 install chromium
   ```
   *(Or run `playwright install chromium` from the Scout bin directory).*

### Running the Application

You need to run both the Scraper (Scout) and the Dashboard. In separate terminals:

```bash
# Run the Background Worker
dotnet run --project RoyConsult.SalesAgent.Scout/RoyConsult.SalesAgent.Scout.csproj
```

```bash
# Run the Blazor Dashboard
dotnet run --project RoyConsult.SalesAgent.Dashboard/RoyConsult.SalesAgent.Dashboard.csproj
```

Navigate to the local URL provided by the Dashboard output (usually `http://localhost:5072` or `https://localhost:7197`).

---

Built with ❤️ by [Ayomide-R](https://github.com/Ayomide-R)
