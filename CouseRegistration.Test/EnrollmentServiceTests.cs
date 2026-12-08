using CourseRegistration.Api.Domain;
using CourseRegistration.Api.Services;

namespace CouseRegistration.Test;

public class EnrollmentServiceTests
{
    private const string OfferingId = "course-101";
    private const string PrerequisiteId = "intro-101";

    [Fact]
    public void Enroll_WithAvailableCapacity_EnrollsLearner()
    {
        var service = CreateService(2, Eligible("learner-001"));

        var result = service.Enroll(OfferingId, "learner-001");

        Assert.Equal(EnrollmentStatus.Enrolled, result.Status);
        Assert.Equal(["learner-001"], service.GetOffering(OfferingId)!.EnrolledLearnerIds);
    }

    [Fact]
    public void Enroll_WhenAtCapacity_AddsEligibleLearnerToWaitlist()
    {
        var service = CreateService(1, Eligible("learner-001"), Eligible("learner-002"));
        service.Enroll(OfferingId, "learner-001");

        var result = service.Enroll(OfferingId, "learner-002");

        Assert.Equal(EnrollmentStatus.Waitlisted, result.Status);
        var snapshot = service.GetOffering(OfferingId)!;
        Assert.Equal(["learner-001"], snapshot.EnrolledLearnerIds);
        Assert.Equal(["learner-002"], snapshot.WaitlistedLearnerIds);
    }

    [Fact]
    public void Enroll_DuplicateRequestsDoNotCreateDuplicateRecords()
    {
        var service = CreateService(1, Eligible("learner-001"), Eligible("learner-002"));
        service.Enroll(OfferingId, "learner-001");
        service.Enroll(OfferingId, "learner-002");

        Assert.Equal(
            EnrollmentStatus.AlreadyEnrolled,
            service.Enroll(OfferingId, "learner-001").Status);
        Assert.Equal(
            EnrollmentStatus.AlreadyWaitlisted,
            service.Enroll(OfferingId, "learner-002").Status);

        var snapshot = service.GetOffering(OfferingId)!;
        Assert.Equal(["learner-001"], snapshot.EnrolledLearnerIds);
        Assert.Equal(["learner-002"], snapshot.WaitlistedLearnerIds);
    }

    [Fact]
    public void Drop_PromotesEarliestWaitlistedLearner()
    {
        var service = CreateService(
            1,
            Eligible("learner-enrolled"),
            Eligible("learner-first"),
            Eligible("learner-second"));
        service.Enroll(OfferingId, "learner-enrolled");
        service.Enroll(OfferingId, "learner-first");
        service.Enroll(OfferingId, "learner-second");

        var result = service.Drop(OfferingId, "learner-enrolled");

        Assert.Equal(EnrollmentStatus.DroppedAndPromoted, result.Status);
        Assert.Equal(["learner-first"], result.PromotedLearnerIds);
        var snapshot = service.GetOffering(OfferingId)!;
        Assert.Equal(["learner-first"], snapshot.EnrolledLearnerIds);
        Assert.Equal(["learner-second"], snapshot.WaitlistedLearnerIds);
    }

    [Fact]
    public void Drop_SkipsIneligibleWaitlistedLearnerAndLeavesThemWaiting()
    {
        var firstWaitlisted = Eligible("learner-first");
        var service = CreateService(
            1,
            Eligible("learner-enrolled"),
            firstWaitlisted,
            Eligible("learner-next"));
        service.Enroll(OfferingId, "learner-enrolled");
        service.Enroll(OfferingId, "learner-first");
        service.Enroll(OfferingId, "learner-next");

        firstWaitlisted.CompletedPrerequisiteIds.Remove(PrerequisiteId);

        var result = service.Drop(OfferingId, "learner-enrolled");

        Assert.Equal(EnrollmentStatus.DroppedAndPromoted, result.Status);
        Assert.Equal(["learner-next"], result.PromotedLearnerIds);
        var snapshot = service.GetOffering(OfferingId)!;
        Assert.Equal(["learner-next"], snapshot.EnrolledLearnerIds);
        Assert.Equal(["learner-first"], snapshot.WaitlistedLearnerIds);
    }

    [Fact]
    public void Enroll_WhenPrerequisiteIsMissing_RejectsLearnerWithoutChangingState()
    {
        var ineligibleLearner = new Learner("learner-ineligible", []);
        var service = CreateService(1, ineligibleLearner);

        var result = service.Enroll(OfferingId, ineligibleLearner.Id);

        Assert.Equal(EnrollmentStatus.PrerequisiteNotMet, result.Status);
        Assert.Empty(service.GetOffering(OfferingId)!.EnrolledLearnerIds);
        Assert.Empty(service.GetOffering(OfferingId)!.WaitlistedLearnerIds);
    }

    [Fact]
    public void Enroll_AndDropWithBlankIds_ReturnInvalidRequest()
    {
        var service = CreateService(1, Eligible("learner-001"));

        Assert.Equal(EnrollmentStatus.InvalidRequest, service.Enroll("", "learner-001").Status);
        Assert.Equal(EnrollmentStatus.InvalidRequest, service.Enroll(OfferingId, " ").Status);
        Assert.Equal(EnrollmentStatus.InvalidRequest, service.Drop("", "learner-001").Status);
        Assert.Equal(EnrollmentStatus.InvalidRequest, service.Drop(OfferingId, " ").Status);
    }

    [Fact]
    public void Enroll_AndDropWithUnknownIds_ReturnNotFound()
    {
        var service = CreateService(1, Eligible("learner-001"));

        Assert.Equal(
            EnrollmentStatus.OfferingNotFound,
            service.Enroll("unknown-course", "learner-001").Status);
        Assert.Equal(
            EnrollmentStatus.LearnerNotFound,
            service.Enroll(OfferingId, "unknown-learner").Status);
        Assert.Equal(
            EnrollmentStatus.OfferingNotFound,
            service.Drop("unknown-course", "learner-001").Status);
        Assert.Equal(
            EnrollmentStatus.LearnerNotFound,
            service.Drop(OfferingId, "unknown-learner").Status);
    }

    [Fact]
    public void Drop_RepeatedDropReturnsNotEnrolledWithoutChangingState()
    {
        var service = CreateService(
            1,
            Eligible("learner-enrolled"),
            Eligible("learner-first"),
            Eligible("learner-second"));
        service.Enroll(OfferingId, "learner-enrolled");
        service.Enroll(OfferingId, "learner-first");
        service.Enroll(OfferingId, "learner-second");

        Assert.Equal(
            EnrollmentStatus.DroppedAndPromoted,
            service.Drop(OfferingId, "learner-enrolled").Status);
        Assert.Equal(
            EnrollmentStatus.NotEnrolled,
            service.Drop(OfferingId, "learner-enrolled").Status);

        var snapshot = service.GetOffering(OfferingId)!;
        Assert.Equal(["learner-first"], snapshot.EnrolledLearnerIds);
        Assert.Equal(["learner-second"], snapshot.WaitlistedLearnerIds);
    }

    [Fact]
    public async Task Enroll_ConcurrentRequestsRespectCapacityAndKeepEveryLearnerOnce()
    {
        const int capacity = 5;
        const int learnerCount = 40;
        var learners = Enumerable
            .Range(1, learnerCount)
            .Select(index => Eligible($"learner-{index:D2}"))
            .ToArray();
        var service = CreateService(capacity, learners);

        var results = await Task.WhenAll(
            learners.Select(learner => Task.Run(() => service.Enroll(OfferingId, learner.Id))));

        Assert.Equal(capacity, results.Count(result => result.Status == EnrollmentStatus.Enrolled));
        Assert.Equal(
            learnerCount - capacity,
            results.Count(result => result.Status == EnrollmentStatus.Waitlisted));

        var snapshot = service.GetOffering(OfferingId)!;
        var allRegisteredIds = snapshot.EnrolledLearnerIds
            .Concat(snapshot.WaitlistedLearnerIds)
            .ToArray();
        Assert.Equal(capacity, snapshot.EnrolledLearnerIds.Count);
        Assert.Equal(learnerCount, allRegisteredIds.Length);
        Assert.Equal(learnerCount, allRegisteredIds.Distinct(StringComparer.Ordinal).Count());
    }

    private static EnrollmentService CreateService(int capacity, params Learner[] learners)
    {
        var store = new CourseOfferingStore(
            OfferingId,
            capacity,
            PrerequisiteId,
            learners);
        return new EnrollmentService(store);
    }

    private static Learner Eligible(string learnerId) =>
        new(learnerId, [PrerequisiteId]);
}
