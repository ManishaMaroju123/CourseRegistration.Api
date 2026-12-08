namespace CourseRegistration.Api.Domain;

public sealed class CourseOfferingState
{
    public CourseOfferingState(
        string offeringId,
        int capacity,
        string requiredPrerequisiteId,
        IEnumerable<Learner> learners)
    {
        if (string.IsNullOrWhiteSpace(offeringId))
        {
            throw new ArgumentException("Offering ID is required.", nameof(offeringId));
        }

        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be positive.");
        }

        if (string.IsNullOrWhiteSpace(requiredPrerequisiteId))
        {
            throw new ArgumentException(
                "A required prerequisite ID is required.",
                nameof(requiredPrerequisiteId));
        }

        OfferingId = offeringId;
        Capacity = capacity;
        RequiredPrerequisiteId = requiredPrerequisiteId;
        Learners = learners.ToDictionary(learner => learner.Id, StringComparer.Ordinal);
    }

    public string OfferingId { get; }

    public int Capacity { get; }

    public string RequiredPrerequisiteId { get; }

    public Dictionary<string, Learner> Learners { get; }

    public HashSet<string> EnrolledLearnerIds { get; } = new(StringComparer.Ordinal);

    public LinkedList<string> Waitlist { get; } = new();
}
