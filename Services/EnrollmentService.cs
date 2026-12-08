using CourseRegistration.Api.Domain;

namespace CourseRegistration.Api.Services;

public sealed class EnrollmentService(CourseOfferingStore store)
{
    public EnrollmentResult Enroll(string offeringId, string learnerId)
    {
        if (string.IsNullOrWhiteSpace(offeringId) || string.IsNullOrWhiteSpace(learnerId))
        {
            return Result(EnrollmentStatus.InvalidRequest, "Offering ID and learner ID are required.");
        }

        lock (store.SyncRoot)
        {
            var state = store.State;
            if (!string.Equals(offeringId, state.OfferingId, StringComparison.Ordinal))
            {
                return Result(EnrollmentStatus.OfferingNotFound, "Offering was not found.");
            }

            if (!state.Learners.TryGetValue(learnerId, out var learner))
            {
                return Result(EnrollmentStatus.LearnerNotFound, "Learner was not found.");
            }

            if (state.EnrolledLearnerIds.Contains(learnerId))
            {
                return Result(EnrollmentStatus.AlreadyEnrolled, "Learner is already enrolled.");
            }

            if (state.Waitlist.Contains(learnerId))
            {
                return Result(EnrollmentStatus.AlreadyWaitlisted, "Learner is already waitlisted.");
            }

            if (!learner.IsEligibleFor(state.RequiredPrerequisiteId))
            {
                return Result(
                    EnrollmentStatus.PrerequisiteNotMet,
                    "Learner does not meet the offering prerequisite.");
            }

            PromoteEligibleWaitlistedLearners(state);

            if (state.EnrolledLearnerIds.Count < state.Capacity)
            {
                state.EnrolledLearnerIds.Add(learnerId);
                return Result(EnrollmentStatus.Enrolled, "Learner enrolled successfully.");
            }

            state.Waitlist.AddLast(learnerId);
            return Result(EnrollmentStatus.Waitlisted, "Offering is full; learner added to waitlist.");
        }
    }

    public EnrollmentResult Drop(string offeringId, string learnerId)
    {
        if (string.IsNullOrWhiteSpace(offeringId) || string.IsNullOrWhiteSpace(learnerId))
        {
            return Result(EnrollmentStatus.InvalidRequest, "Offering ID and learner ID are required.");
        }

        lock (store.SyncRoot)
        {
            var state = store.State;
            if (!string.Equals(offeringId, state.OfferingId, StringComparison.Ordinal))
            {
                return Result(EnrollmentStatus.OfferingNotFound, "Offering was not found.");
            }

            if (!state.Learners.ContainsKey(learnerId))
            {
                return Result(EnrollmentStatus.LearnerNotFound, "Learner was not found.");
            }

            if (!state.EnrolledLearnerIds.Remove(learnerId))
            {
                return Result(EnrollmentStatus.NotEnrolled, "Learner is not enrolled.");
            }

            var promotedLearners = PromoteEligibleWaitlistedLearners(state);
            return promotedLearners.Count > 0
                ? Result(
                    EnrollmentStatus.DroppedAndPromoted,
                    "Learner dropped; eligible waitlisted learner(s) promoted.",
                    promotedLearners)
                : Result(EnrollmentStatus.Dropped, "Learner dropped; no eligible waitlisted learner was available.");
        }
    }

    public OfferingSnapshot? GetOffering(string offeringId)
    {
        lock (store.SyncRoot)
        {
            var state = store.State;
            if (!string.Equals(offeringId, state.OfferingId, StringComparison.Ordinal))
            {
                return null;
            }

            return new OfferingSnapshot(
                state.OfferingId,
                state.Capacity,
                state.EnrolledLearnerIds.Order(StringComparer.Ordinal).ToArray(),
                state.Waitlist.ToArray());
        }
    }

    private static List<string> PromoteEligibleWaitlistedLearners(CourseOfferingState state)
    {
        var promoted = new List<string>();

        while (state.EnrolledLearnerIds.Count < state.Capacity)
        {
            var candidate = state.Waitlist.First;
            while (candidate is not null)
            {
                var learner = state.Learners[candidate.Value];
                if (learner.IsEligibleFor(state.RequiredPrerequisiteId))
                {
                    break;
                }

                candidate = candidate.Next;
            }

            if (candidate is null)
            {
                break;
            }

            var learnerId = candidate.Value;
            state.Waitlist.Remove(candidate);
            state.EnrolledLearnerIds.Add(learnerId);
            promoted.Add(learnerId);
        }

        return promoted;
    }

    private static EnrollmentResult Result(
        EnrollmentStatus status,
        string message,
        IReadOnlyList<string>? promotedLearnerIds = null) =>
        new(status, message, promotedLearnerIds ?? Array.Empty<string>());
}
