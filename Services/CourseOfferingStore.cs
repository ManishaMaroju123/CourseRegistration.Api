using CourseRegistration.Api.Domain;

namespace CourseRegistration.Api.Services;

public sealed class CourseOfferingStore
{
    internal object SyncRoot { get; } = new();

    internal CourseOfferingState State { get; }

    public CourseOfferingStore(
        string offeringId,
        int capacity,
        string requiredPrerequisiteId,
        IEnumerable<Learner> learners)
    {
        State = new CourseOfferingState(
            offeringId,
            capacity,
            requiredPrerequisiteId,
            learners);
    }
}
