# Course Registration Design Specification

## Scope and service boundary

This project implements one bounded course-offering workflow: enrollment, dropping, and waitlist promotion. It is an ASP.NET Core minimal API backed by a single in-memory offering. It does not provide a course catalog, identity system, database, or registration frontend.

`EnrollmentEndpoints` handles HTTP input and maps service outcomes to HTTP responses. `EnrollmentService` owns the enrollment rules. `CourseOfferingStore` holds the offering state and is registered as a singleton in `Program.cs`.

## API

| Method and route | Input | Behavior |
| --- | --- | --- |
| `POST /offerings/{offeringId}/enrollments` | JSON body: `{"learnerId":"learner-001"}` | Enrolls an eligible learner if capacity is available; otherwise adds them to the waitlist. |
| `DELETE /offerings/{offeringId}/enrollments/{learnerId}` | Offering and learner IDs in the route | Drops an enrolled learner and promotes eligible waitlisted learner(s) if seats open. |
| `GET /offerings/{offeringId}/` | Offering ID in the route | Returns capacity, enrolled learner IDs, and waitlist IDs. |

Successful enrollment, waitlisting, and drop outcomes return `200`. Duplicate enrollment, duplicate waitlist requests, and drops for learners who are not enrolled return `409`. Invalid requests return `400`; unmet prerequisites return `422`; unknown offerings or learners return `404`.

## State and invariants

`CourseOfferingState` contains the offering ID, positive capacity, required prerequisite ID, a learner dictionary, a set of enrolled learner IDs, and a linked-list waitlist. Learner IDs and prerequisite IDs use ordinal comparison.

The service maintains these invariants:

- The enrolled count does not exceed capacity.
- A learner is not added more than once to the active enrollment or waitlist.
- A learner on the waitlist is removed from it when promoted.
- Only learners who have completed the required prerequisite may enroll or be promoted.
- A drop for a learner who is not enrolled does not change enrollment or waitlist state.

Enrollment checks that the offering and learner exist, rejects duplicate active enrollment or waitlisting, and checks prerequisite eligibility. If capacity is full, an eligible learner is appended to the end of the waitlist.

On a successful drop, the service opens a seat and scans the waitlist in order. It promotes the earliest eligible learner and repeats while seats remain and eligible waitlisted learners are available.

## Eligibility and waitlist assumptions

- The configured prerequisite is `intro-101`; eligibility means the learner's completed-prerequisite set contains that ID.
- Eligibility is checked both when a learner requests enrollment and when the service considers a learner for promotion.
- An ineligible waitlisted learner is skipped but remains in their original queue position. The next eligible learner may be promoted. This preserves order among eligible learners and allows a skipped learner to remain queued.
- The implementation interprets "enroll only once" as one active enrollment or waitlist entry at a time. A learner may enroll again after a successful drop because the in-memory state does not retain enrollment history. If the requirement means lifetime uniqueness, history must be added and this behavior changed.
- The sample is seeded with one offering, capacity two, three eligible learners, and one ineligible learner.

## Concurrency and persistence

The store has one synchronization object. `Enroll`, `Drop`, and `GetOffering` lock it while reading or changing the shared offering state, so each operation observes a consistent state within a single API process. The test suite includes concurrent enrollment requests to verify capacity and uniqueness.

State is held only in process memory. It is initialized from `Program.cs` on startup, is not shared across multiple API processes, and is lost when the process restarts. This is an intentional prototype tradeoff; no database or distributed locking is included.

## Verification

Focused automated tests cover available and full capacity, duplicate requests, FIFO promotion, skipping an ineligible waitlisted learner, prerequisite failure, invalid and unknown IDs, repeated drops, and concurrent enrollment requests.

From the project directory, run:

```powershell
dotnet build .\CourseRegistration.Api.csproj
dotnet test .\CouseRegistration.Test\CouseRegistration.Test.csproj
```

See [AI_USAGE.md](./AI_USAGE.md) for the prompts, AI response summaries, implementation decisions, and verification record.
