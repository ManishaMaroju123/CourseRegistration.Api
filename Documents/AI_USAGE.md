# AI Usage Record

## Purpose

AI assistance was used to analyze the assessment requirements, propose a minimal implementation structure, generate implementation suggestions, and configure Swagger. Suggestions were reviewed against the starter project and the stated scope; they were not treated as proof of correctness.

The original notes did not record the model/version or retain complete response transcripts. Prompt 3 is reproduced as recorded; the other prompts are normalized for readability without changing their intent.

For this submission, I translated the assessment into acceptance criteria, confirmed and documented the prerequisite and skip-and-retain policies, guided Copilot with requirements, architecture, implementation, and Swagger prompts, reviewed and adapted its suggestions to the starter project, ran the tests, and prepared the design and setup documentation.

## Prompts and decisions

### 1. Requirement analysis

**Prompt:** “Understand the requirement and break down the course-registration FIFO waitlist service using ASP.NET Core Web API and C#. Identify the business rules, edge cases, and acceptance criteria.”

**Response summary:** Recommended limiting the work to one offering, defining prerequisite and waitlist assumptions, preventing duplicate active registrations, making state changes atomic, and testing capacity, promotion, invalid requests, and concurrency.

**Disposition:** Accepted the bounded scope, prerequisite checks, FIFO promotion, duplicate prevention, and skip-and-retain policy for ineligible waitlisted learners. Adapted the eligibility rule to the seeded prerequisite `intro-101`. The implementation interprets “enroll only once” as one active enrollment or waitlist entry; re-enrollment after a successful drop is possible because enrollment history is not stored. This limitation is documented in `DESIGN_SPECIFICATION.md`.

**Verification:** Compared the rules with `EnrollmentService` and added service tests for eligibility, FIFO promotion, skip-and-retain behavior, duplicates, drops, and concurrent enrollment.

### 2. Minimal architecture

**Prompt:** “Design a minimal ASP.NET Core Web API project structure using C#, in-memory storage, and xUnit. Explain each component. Do not add a frontend or database.”

**Response summary:** Suggested separating HTTP endpoints, request contracts, domain state, service logic, and tests, with a lock protecting each complete operation in the in-memory implementation.

**Disposition:** Accepted the separation of HTTP, domain, and service responsibilities and the in-memory locking approach. Adapted the proposed directory layout to the supplied project: the test project remains nested under the API directory, uses the existing `CouseRegistration.Test` project name, and references the API. No frontend or database was added.

**Verification:** Reviewed `Program.cs`, `Endpoints/`, `Domain/`, `Services/`, and both project files. The API project excludes the nested test project's generated files to prevent recursive build-output inclusion.

### 3. Implementation generation

**Prompt as recorded:** “Generate the code then Copilot has generated the code.”

**Response summary:** AI-assisted code generation provided an implementation starting point for the enrollment workflow.

**Disposition:** Used and adapted generated suggestions to fit the starter project and the agreed scope. The resulting implementation uses the existing minimal API layout, keeps state in memory, and applies the prerequisite and waitlist rules in the service. Suggestions for out-of-scope product features such as a frontend, database, or integrations were not implemented.

**Verification:** Ran the test project and reviewed the resulting state transitions and HTTP outcome mapping.

### 4. Swagger

**Prompt:** “Implement Swagger in the current project.”

**Response summary:** Added Swagger generation and Swagger UI configuration for the existing API.

**Disposition:** Accepted the Swagger integration using the existing ASP.NET Core application setup. Swagger UI is enabled in the Development environment.

**Verification:** The API and test projects build; the documented launch profile and URL are in `SETUP_AND_TESTING.md`.

## Files and engineering work

The AI-assisted work was applied and reviewed in `Program.cs`, `CourseRegistration.Api.csproj`, `Endpoints/EnrollmentEndpoints.cs`, `Domain/`, `Services/`, and `CouseRegistration.Test/EnrollmentServiceTests.cs`. Related requirements, design assumptions, and run instructions are documented in `DESIGN_SPECIFICATION.md` and `SETUP_AND_TESTING.md`.

## Test evidence

The latest recorded test run used:

```powershell
dotnet test .\CouseRegistration.Test\CouseRegistration.Test.csproj --no-restore
```

Result: **10 passed, 0 failed, 0 skipped**. Coverage includes available and full capacity, duplicate requests, FIFO promotion, retaining skipped ineligible learners, prerequisite failure, invalid and unknown IDs, repeated drops, and concurrent enrollment requests.
