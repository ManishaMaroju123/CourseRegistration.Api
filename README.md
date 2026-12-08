# Course Registration API

A .NET 10 minimal API for enrolling learners in one course offering, checking prerequisites, managing a FIFO waitlist, and promoting eligible learners when a seat opens.

## Features

- Enroll an eligible learner when capacity is available.
- Add eligible learners to the waitlist when the offering is full.
- Prevent duplicate active enrollment or waitlist entries.
- Drop an enrolled learner and promote the earliest eligible waitlisted learner.
- Skip ineligible waitlisted learners during promotion while keeping them in their original queue positions.
- Protect shared in-memory state with a lock within the running API process.
- Explore the API through Swagger UI.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## Run locally

Open PowerShell in the repository root (the directory containing `CourseRegistration.Api.csproj`) and run:

```powershell
dotnet restore .\CourseRegistration.Api.csproj
dotnet run --launch-profile http
```

Open Swagger UI at [http://localhost:5211/swagger](http://localhost:5211/swagger).

Stop the API with `Ctrl+C`.

## API endpoints

| Method | Route | Description |
| --- | --- | --- |
| `POST` | `/offerings/{offeringId}/enrollments` | Enroll or waitlist a learner. |
| `DELETE` | `/offerings/{offeringId}/enrollments/{learnerId}` | Drop an enrolled learner and attempt waitlist promotion. |
| `GET` | `/offerings/{offeringId}/` | Get offering capacity, enrolled learners, and waitlist. |

The sample offering is `course-101`, with capacity `2` and prerequisite `intro-101`. Seeded eligible learners are `learner-001`, `learner-002`, and `learner-003`; `learner-ineligible` has not completed the prerequisite.

### Example requests (PowerShell)

Enroll two learners to fill the offering, then put a third learner on the waitlist:

```powershell
$baseUrl = "http://localhost:5211/offerings/course-101"

$body = @{ learnerId = "learner-001" } | ConvertTo-Json
Invoke-RestMethod -Method Post -Uri "$baseUrl/enrollments" -ContentType "application/json" -Body $body

$body = @{ learnerId = "learner-002" } | ConvertTo-Json
Invoke-RestMethod -Method Post -Uri "$baseUrl/enrollments" -ContentType "application/json" -Body $body

$body = @{ learnerId = "learner-003" } | ConvertTo-Json
Invoke-RestMethod -Method Post -Uri "$baseUrl/enrollments" -ContentType "application/json" -Body $body
```

View the offering and waitlist:

```powershell
Invoke-RestMethod -Method Get -Uri "$baseUrl/"
```

Drop an enrolled learner. The earliest eligible waitlisted learner is promoted:

```powershell
Invoke-RestMethod -Method Delete -Uri "$baseUrl/enrollments/learner-001"
```

An ineligible learner can be tested by posting `{"learnerId":"learner-ineligible"}`; the API responds with `422 Unprocessable Entity`.

## HTTP outcomes

- `200 OK` — enrolled, waitlisted, dropped, dropped and promoted, or offering snapshot returned.
- `400 Bad Request` — missing or invalid request data.
- `404 Not Found` — offering or learner does not exist.
- `409 Conflict` — already enrolled, already waitlisted, or learner is not enrolled for a drop.
- `422 Unprocessable Entity` — learner does not meet the prerequisite.

## Run tests

From the repository root:

```powershell
dotnet test .\CouseRegistration.Test\CouseRegistration.Test.csproj
```

The xUnit suite covers capacity, duplicate requests, FIFO promotion, skip-and-retain behavior, prerequisite checks, invalid and unknown IDs, repeated drops, and concurrent enrollment requests.

## Design and limitations

- Eligibility is based on completion of prerequisite `intro-101`.
- An ineligible waitlisted learner is skipped for promotion but remains on the waitlist in the original position.
- “Enroll only once” currently means one active enrollment or waitlist entry at a time. Since history is not stored, a learner may enroll again after dropping.
- State is in memory, resets when the API restarts, and is not shared across multiple API processes.
- The test project is nested under the API project directory; the API project excludes its generated test files to avoid recursive build-output inclusion.

See [Documents/DESIGN_SPECIFICATION.md](Documents/DESIGN_SPECIFICATION.md) for invariants, concurrency, and assumptions; [Documents/SETUP_AND_TESTING.md](Documents/SETUP_AND_TESTING.md) for more setup details; and [Documents/AI_USAGE.md](Documents/AI_USAGE.md) for the AI-assisted work record.
