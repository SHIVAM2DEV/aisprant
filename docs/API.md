# ASPIRANT API

Base path: `/api`

## Auth

```http
POST /auth/register
POST /auth/login
POST /auth/refresh
POST /auth/logout
GET /auth/sessions
```

Register body:

```json
{
  "userId": "aspirant01",
  "password": "password123",
  "displayName": "Aspirant"
}
```

Login body:

```json
{
  "userId": "aspirant01",
  "password": "password123",
  "deviceName": "Chrome on Android"
}
```

Both return:

```json
{
  "data": {
    "id": "uuid",
    "userId": "aspirant01",
    "displayName": "Aspirant",
    "role": "Student",
    "token": "jwt",
    "expiresAt": "2026-05-08T17:30:00Z",
    "refreshToken": "opaque-token",
    "refreshTokenExpiresAt": "2026-06-07T16:30:00Z"
  },
  "message": "OK"
}
```

Refresh body:

```json
{
  "refreshToken": "opaque-token",
  "deviceName": "Chrome on Android"
}
```

## Topics

Requires bearer token.

```http
GET /topics?query=percentage&page=1&pageSize=20
GET /topics/{id}
```

## Questions

Requires bearer token.

```http
GET /questions?topicId={topicId}&page=1&pageSize=20
GET /questions/practice-set?topicId={topicId}&count=20
```

Use `Accept-Language: hi` to receive Hindi question text, options, and explanations where applicable.
Practice question responses do not include correct answers.

## Preparation Sessions

Requires bearer token.

```http
POST /preparation-sessions
GET /preparation-sessions/{id}
POST /preparation-sessions/{id}/answers
POST /preparation-sessions/{id}/submit
```

Start body:

```json
{
  "topicId": "uuid",
  "count": 20
}
```

Submit answer body:

```json
{
  "questionId": "uuid",
  "selectedAnswer": "A",
  "timeSpentSeconds": 12
}
```

Answer feedback returns `correctAnswer`, `isCorrect`, and `explanation` immediately because this is Preparation Mode.

Submit session body:

```json
{
  "totalSeconds": 420
}
```

## Real Exam Sessions

Requires bearer token.

```http
POST /real-exam-sessions
GET /real-exam-sessions/{id}
POST /real-exam-sessions/{id}/answers
POST /real-exam-sessions/{id}/mark-review
POST /real-exam-sessions/{id}/submit
```

Start body:

```json
{
  "topicId": "uuid",
  "count": 20
}
```

Save answer body:

```json
{
  "questionId": "uuid",
  "selectedAnswer": "A",
  "timeSpentSeconds": 18
}
```

Skip uses the same endpoint with `selectedAnswer: null`.

Mark for review body:

```json
{
  "questionId": "uuid",
  "isMarkedForReview": true
}
```

Submit body:

```json
{
  "totalSeconds": 1200
}
```

Real Exam Mode never returns correct answers or explanations before final submission.

## Analytics

Requires bearer token.

```http
GET /analytics/dashboard
GET /analytics/sessions/{sessionId}
```

Session analytics are generated automatically when a Preparation Mode or Real Exam Mode session is submitted.

Dashboard analytics include:

- total questions solved
- overall accuracy
- practice streak
- weak topics
- strong topics
- recent sessions
- most mistakes area
- average solving speed

## Retention

Requires bearer token.

```http
GET /retention/summary
```

Returns daily goal progress, XP, level, badges, practice heatmap, weak topics, revision queue count, recommended topic, comeback reminder, and mock readiness score.

## Weekly Reports

Requires bearer token.

```http
GET /weekly-reports/current
GET /weekly-reports/{weekStartDate}
```

`weekStartDate` is normalized to the Monday of that week.

Weekly reports include:

- weekly performance report
- improvement graph data
- topic-wise progress
- time spent
- accuracy trend
- weak-to-strong movement

## Admin

Requires bearer token with `Admin` role.

```http
GET /admin/monitoring
GET /admin/questions?page=1&pageSize=20
POST /admin/questions
PUT /admin/questions/{id}
DELETE /admin/questions/{id}
POST /admin/questions/bulk
GET /admin/topics
POST /admin/topics
PUT /admin/topics/{id}
DELETE /admin/topics/{id}
GET /admin/users
PUT /admin/users/{id}
POST /admin/daily-quiz
GET /admin/audit-logs
```

Admin question body:

```json
{
  "topicId": "uuid",
  "text": "English question",
  "textHi": "Hindi question",
  "optionA": "A",
  "optionAHi": "A Hindi",
  "optionB": "B",
  "optionBHi": "B Hindi",
  "optionC": "C",
  "optionCHi": "C Hindi",
  "optionD": "D",
  "optionDHi": "D Hindi",
  "correctAnswer": "A",
  "explanation": "English explanation",
  "explanationHi": "Hindi explanation",
  "difficulty": "Easy",
  "tags": "topic,tag"
}
```

Security notes:

- JWT access tokens include role claims.
- Refresh tokens are stored server-side as SHA-256 hashes and exposed once to the client.
- Auth endpoints are rate limited separately from general APIs.
- Admin mutations write audit logs.
