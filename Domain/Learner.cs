namespace CourseRegistration.Api.Domain;

public sealed class Learner
{
    public Learner(string id, IEnumerable<string> completedPrerequisiteIds)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Learner ID is required.", nameof(id));
        }

        Id = id;
        CompletedPrerequisiteIds = new HashSet<string>(
            completedPrerequisiteIds,
            StringComparer.Ordinal);
    }

    public string Id { get; }

    public HashSet<string> CompletedPrerequisiteIds { get; }

    public bool IsEligibleFor(string prerequisiteId) =>
        CompletedPrerequisiteIds.Contains(prerequisiteId);
}
