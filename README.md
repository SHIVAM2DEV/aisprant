# ASPIRANT

ASPIRANT is a lightweight, mobile-first practice platform for government exam aspirants.
It is intentionally not a course platform: the product surface is focused on topic search,
question practice, exam simulation, and performance analysis.

## Current Status

Completed:

- Full project architecture for backend and frontend
- PostgreSQL-first database schema through EF Core entities and model configuration
- ASP.NET Core Web API setup targeting .NET 8
- JWT authentication with simple UserID + password login
- Secure PBKDF2 password hashing
- Global exception handling and Swagger configuration
- Angular standalone app setup with lazy routes
- Mobile-first dark UI shell
- Register, login, protected dashboard, and protected topic search pages
- Route guard and JWT API interceptor
- Seed topics and sample questions
- Topic search API with pagination
- Question APIs for topic-wise practice sets
- Angular topic search connected to the backend
- Practice setup screen with 20, 50, 100, and custom question count selection
- Preparation Mode session creation
- One-by-one Preparation Mode UI
- Instant answer feedback with correct answer highlight
- Explanation reveal after answer selection
- Continuous timer, progress bar, question count, and finish summary
- Preparation session answer/result persistence
- Real Exam Mode session creation
- Real Exam Mode silent answer saving
- Navigation panel with answered, skipped, and marked-for-review states
- Mark for review, skip question, and submit exam
- Post-submit score, accuracy, time, correct/wrong, skipped, and review summary
- Analytics generation after every submitted session
- Strong topics, weak topics, improvement topics, average speed, and mistakes area
- Dashboard analytics integration
- Result analysis page for completed sessions
- Weekly performance report generation
- Weekly improvement graph data
- Topic-wise weekly progress
- Weekly time spent and accuracy trend
- Weak-to-strong topic movement
- Weekly Analysis page

Pending by phase:

- Phase 7: UI and mobile optimization
- Phase 8: free deployment setup on Vercel, Render/Railway, and Neon

## Architecture

```text
ASPIRANT
├─ frontend/                         Angular standalone app
│  ├─ src/app/core                   auth service, guard, interceptor, models
│  ├─ src/app/features               lazy route pages
│  ├─ src/app/shared                 reusable UI shell pieces
│  └─ src/environments               frontend API configuration
├─ backend/
│  └─ Aisprant.Api                   ASP.NET Core Web API
│     ├─ Domain/Entities             core entities and enums
│     ├─ Application/Auth            DTOs and auth service
│     ├─ Application/Topics          topic DTOs and services
│     ├─ Application/Questions       question DTOs and services
│     ├─ Application/Sessions        preparation session DTOs and services
│     ├─ Application/Services        JWT and password services
│     ├─ Infrastructure/Data         EF Core DbContext and seed data
│     ├─ Infrastructure/Repositories repository interfaces and implementations
│     ├─ Infrastructure/Middleware   global exception handling
│     └─ Controllers                 REST API endpoints
└─ Aisprant.slnx
```

## Database Schema

Core entities:

- `AppUser`: UserID, display name, password hash, timestamps
- `Topic`: searchable topic catalog with slug and parent topic
- `Question`: MCQ text, 4 options, correct answer, explanation, difficulty, topic
- `PracticeSession`: user practice/exam attempt, mode, score, accuracy, timing
- `UserAnswer`: selected answer, correctness, review flag, time spent
- `PerformanceAnalytics`: session-level strong/weak topics, accuracy, speed, mistakes
- `WeeklyReport`: weekly progress, time spent, trends, weak-to-strong movement

Important indexes:

- unique `Users.UserId`
- unique `Topics.Slug`
- topic lookup on `Topics.Name`
- question filtering on `(TopicId, Difficulty)`
- session history on `(UserId, StartedAt)`
- unique answer per `(PracticeSessionId, QuestionId)`
- weekly report uniqueness on `(UserId, WeekStartDate)`

## Authentication Flow

1. User registers with `displayName`, `userId`, and `password`.
2. Backend normalizes `userId`, validates input, hashes password using PBKDF2-SHA256.
3. Backend stores the user and returns a JWT.
4. Angular persists the JWT in `localStorage`.
5. Route guard protects app pages.
6. HTTP interceptor attaches `Authorization: Bearer <token>` to API requests.

## Phase 2 APIs

All topic/question endpoints require JWT auth.

```http
GET /api/topics?query=percent&page=1&pageSize=20
GET /api/topics/{id}
GET /api/questions?topicId={topicId}&page=1&pageSize=20
GET /api/questions/practice-set?topicId={topicId}&count=20
POST /api/preparation-sessions
GET /api/preparation-sessions/{id}
POST /api/preparation-sessions/{id}/answers
POST /api/preparation-sessions/{id}/submit
POST /api/real-exam-sessions
GET /api/real-exam-sessions/{id}
POST /api/real-exam-sessions/{id}/answers
POST /api/real-exam-sessions/{id}/mark-review
POST /api/real-exam-sessions/{id}/submit
GET /api/analytics/dashboard
GET /api/analytics/sessions/{sessionId}
GET /api/weekly-reports/current
GET /api/weekly-reports/{weekStartDate}
```

Question practice responses intentionally exclude `correctAnswer` and `explanation`.
Preparation mode reveals the correct answer and explanation only after the user submits an option.
Real Exam Mode reveals answers only after final submission summary.

## Backend Setup

Install:

- .NET 8 SDK
- PostgreSQL
- EF Core CLI: `dotnet tool install --global dotnet-ef`

Commands:

```powershell
dotnet restore .\backend\Aisprant.Api\Aisprant.Api.csproj
dotnet ef migrations add InitialCreate --project .\backend\Aisprant.Api
dotnet ef database update --project .\backend\Aisprant.Api
dotnet run --project .\backend\Aisprant.Api
```

API docs:

```text
https://localhost:<port>/swagger
```

Environment example:

```powershell
$env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=aisprant;Username=postgres;Password=postgres"
$env:Jwt__Secret="replace-with-a-long-random-production-secret"
```

## Frontend Setup

Commands:

```powershell
cd .\frontend
npm install
npm start
```

Local app:

```text
http://localhost:4200
```

## Phase 7 Continuation Prompt

Continue ASPIRANT from Phase 6. Implement Phase 7: UI optimization and mobile optimization with responsive refinements, loading states, touch ergonomics, visual polish, reduced clutter, route-level polish, and final low-end-phone performance checks.
