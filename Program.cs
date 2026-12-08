using CourseRegistration.Api.Domain;
using CourseRegistration.Api.Endpoints;
using CourseRegistration.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton(new CourseOfferingStore(
    offeringId: "course-101",
    capacity: 2,
    requiredPrerequisiteId: "intro-101",
    learners:
    [
        new Learner("learner-001", ["intro-101"]),
        new Learner("learner-002", ["intro-101"]),
        new Learner("learner-003", ["intro-101"]),
        new Learner("learner-ineligible", [])
    ]));
builder.Services.AddSingleton<EnrollmentService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

EnrollmentEndpoints.Map(app);
app.Run();

public partial class Program
{
}
