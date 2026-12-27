# DreamLog

> Dream interpretations that cite your past dreams.

DreamLog is a personal AI dream journal that doesn't just analyze your dreams in isolation — it finds connections across your entire dream history. The longer you use it, the deeper and more personal the insights become.

---

## What is DreamLog?

Most dream journals are just notebooks. Most AI dream interpreters treat each dream as a standalone event. DreamLog is different: every interpretation is grounded in *your* past dreams, surfacing recurring symbols, emotional patterns, and themes that span weeks or months.

The core insight is simple — a single dream is a data point, but a year of dreams is a map of your subconscious. DreamLog is built to read that map.

Built for millennials and Gen Z who take their inner life seriously: Jungian psychology enthusiasts, therapy-goers, people doing shadow work, or anyone who has kept a dream journal and wished it could talk back.

## Features

- **AI-powered dream interpretation** — Each dream is analyzed by Google Gemini with depth and psychological framing, not generic fortune-cookie responses
- **Personal pattern analysis** — Cross-dream theme detection over 7, 30, or 90-day windows
- **Dream calendar** — Monthly calendar view with emotion color-dots so you can see your sleep at a glance
- **Emotion trend tracking** — 30-day line chart showing how your dream emotions shift over time
- **Public sharing & community resonance** — Share dreams publicly and let others resonate with the ones that hit home
- **[Coming soon] Personal AI Coach** — RAG-powered interpretations that cite your own past dreams by name

## Tech Stack

| Layer | Technology |
|-------|------------|
| Backend | ASP.NET Core 8 Web API |
| ORM | Entity Framework Core + PostgreSQL 16 |
| AI | Google Gemini API (gemini-2.5-flash) |
| Frontend | React 19 + TypeScript + Vite |
| Styling | Tailwind CSS v3 (dark dreamy theme) |
| State | TanStack Query v5 |
| Routing | React Router v6 |
| Forms | React Hook Form + Zod |

## Getting Started

### Prerequisites

- Docker Desktop
- .NET 8 SDK
- Node.js 18+

### Setup

```bash
# 1. Clone the repo
git clone https://github.com/WinnixShih/DreamDay.git
cd DreamDay

# 2. Start the database
docker compose up -d

# 3. Backend (port 5000)
cd backend/DreamJournal.API
cp appsettings.Development.json.example appsettings.Development.json
# Fill in your PostgreSQL connection string (Gemini API key is optional; AI features stay hidden without it)
dotnet run
# → http://localhost:5000
# → Swagger UI: http://localhost:5000/swagger

# 4. Frontend (port 5173)
cd ../../frontend
npm install
npm run dev
# → http://localhost:5173
```

## Environment Variables

Create `backend/DreamJournal.API/appsettings.Development.json` (excluded from git):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=dreamjournal;Username=postgres;Password=postgres"
  },
  "Gemini": {
    "ApiKey": ""
  },
  "Jwt": {
    "Secret": "your-jwt-secret-here"
  }
}
```

## Contributing

This project is being built in public. Issues, ideas, and PRs are welcome — especially around the AI interpretation layer and the upcoming RAG-based personal coach feature.

## License

MIT
