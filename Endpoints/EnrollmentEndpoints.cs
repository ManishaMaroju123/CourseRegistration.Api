using CourseRegistration.Api.Contracts;
using CourseRegistration.Api.Domain;
using CourseRegistration.Api.Services;

namespace CourseRegistration.Api.Endpoints;

public static class EnrollmentEndpoints
{
    public static void Map(WebApplication app)
    {
        var offerings = app.MapGroup("/offerings/{offeringId}");

        offerings.MapPost("/enrollments", (string offeringId, EnrollRequest? request, EnrollmentService service) =>
        {
            if (request is null)
            {
                return Results.BadRequest(new { message = "A request body is required." });
            }

            return ToHttpResult(service.Enroll(offeringId, request.LearnerId));
        });

        offerings.MapDelete("/enrollments/{learnerId}", (string offeringId, string learnerId, EnrollmentService service) =>
            ToHttpResult(service.Drop(offeringId, learnerId)));

        offerings.MapGet("/", (string offeringId, EnrollmentService service) =>
        {
            var snapshot = service.GetOffering(offeringId);
            return snapshot is null ? Results.NotFound() : Results.Ok(snapshot);
        });
    }

    private static IResult ToHttpResult(EnrollmentResult result) =>
        result.Status switch
        {
            EnrollmentStatus.Enrolled or
            EnrollmentStatus.Waitlisted or
            EnrollmentStatus.Dropped or
            EnrollmentStatus.DroppedAndPromoted => Results.Ok(result),

            EnrollmentStatus.AlreadyEnrolled or
            EnrollmentStatus.AlreadyWaitlisted or
            EnrollmentStatus.NotEnrolled => Results.Conflict(result),

            EnrollmentStatus.PrerequisiteNotMet => Results.UnprocessableEntity(result),
            EnrollmentStatus.InvalidRequest => Results.BadRequest(result),

            EnrollmentStatus.OfferingNotFound or
            EnrollmentStatus.LearnerNotFound => Results.NotFound(result),

            _ => throw new InvalidOperationException($"Unhandled enrollment status: {result.Status}")
        };
}
