namespace CourseRegistration.Api.Domain;

public enum EnrollmentStatus
{
    Enrolled,
    Waitlisted,
    AlreadyEnrolled,
    AlreadyWaitlisted,
    PrerequisiteNotMet,
    Dropped,
    DroppedAndPromoted,
    NotEnrolled,
    InvalidRequest,
    OfferingNotFound,
    LearnerNotFound
}

public sealed record EnrollmentResult(
    EnrollmentStatus Status,
    string Message,
    IReadOnlyList<string> PromotedLearnerIds);

public sealed record OfferingSnapshot(
    string OfferingId,
    int Capacity,
    IReadOnlyList<string> EnrolledLearnerIds,
    IReadOnlyList<string> WaitlistedLearnerIds);
